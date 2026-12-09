using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using Kairo.Core.Comum.Constantes;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Autenticacao;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Mapeadores;
using Kairo.Core.Validacoes;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Kairo.Core.Servicos;

public sealed class ServicoDeAutenticacao : IServicoDeAutenticacao
{
    private readonly UserManager<Usuario> _gerenciadorDeUsuarios;
    private readonly KairoDbContext _contexto;
    private readonly IServicoDeEmail _servicoDeEmail;
    private readonly OpcoesJwt _opcoesJwt;
    private readonly TimeProvider _relogio;
    private readonly IValidator<RegistrarUsuarioRequest> _validadorRegistro;
    private readonly IValidator<LoginRequest> _validadorLogin;
    private readonly IValidator<SolicitarRecuperacaoSenhaRequest> _validadorSolicitarRecuperacao;
    private readonly IValidator<RedefinirSenhaRequest> _validadorRedefinir;
    private readonly ILogger<ServicoDeAutenticacao> _logger;

    public ServicoDeAutenticacao(
        UserManager<Usuario> gerenciadorDeUsuarios,
        KairoDbContext contexto,
        IServicoDeEmail servicoDeEmail,
        IOptions<OpcoesJwt> opcoesJwt,
        TimeProvider relogio,
        IValidator<RegistrarUsuarioRequest> validadorRegistro,
        IValidator<LoginRequest> validadorLogin,
        IValidator<SolicitarRecuperacaoSenhaRequest> validadorSolicitarRecuperacao,
        IValidator<RedefinirSenhaRequest> validadorRedefinir,
        ILogger<ServicoDeAutenticacao> logger)
    {
        _gerenciadorDeUsuarios = gerenciadorDeUsuarios;
        _contexto = contexto;
        _servicoDeEmail = servicoDeEmail;
        _opcoesJwt = opcoesJwt.Value;
        _relogio = relogio;
        _validadorRegistro = validadorRegistro;
        _validadorLogin = validadorLogin;
        _validadorSolicitarRecuperacao = validadorSolicitarRecuperacao;
        _validadorRedefinir = validadorRedefinir;
        _logger = logger;
    }

    public async Task<AutenticacaoResponse> RegistrarAsync(
        RegistrarUsuarioRequest request,
        bool retornarRefreshNoCorpo,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorRegistro, request, cancellationToken);

        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var existente = await _gerenciadorDeUsuarios.FindByEmailAsync(emailNormalizado);
        if (existente is not null)
            throw new ExcecaoDeConflito("Ja existe uma conta cadastrada com este e-mail.");

        var agora = _relogio.GetUtcNow();
        var usuario = new Usuario(request.Nome, emailNormalizado, request.FusoHorario, agora);

        var resultado = await _gerenciadorDeUsuarios.CreateAsync(usuario, request.Senha);
        if (!resultado.Succeeded)
        {
            var erros = resultado.Errors
                .GroupBy(e => e.Code)
                .ToDictionary(g => g.Key, g => g.Select(e => e.Description).ToArray());
            throw new ExcecaoDeValidacao("Nao foi possivel concluir o cadastro.", erros);
        }

        await CriarEstruturaInicialDoUsuarioAsync(usuario.Id, agora, cancellationToken);

        _logger.LogInformation("Novo usuario cadastrado com sucesso: {UsuarioId}", usuario.Id);

        return await EmitirTokensAsync(usuario, request.DispositivoId, Guid.NewGuid(), retornarRefreshNoCorpo, cancellationToken);
    }

    public async Task<AutenticacaoResponse> LoginAsync(
        LoginRequest request,
        bool retornarRefreshNoCorpo,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorLogin, request, cancellationToken);

        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var usuario = await _gerenciadorDeUsuarios.FindByEmailAsync(emailNormalizado);
        if (usuario is null)
            throw new ExcecaoNaoAutorizado("Credenciais invalidas.");

        if (await _gerenciadorDeUsuarios.IsLockedOutAsync(usuario))
            throw new ExcecaoNaoAutorizado("Conta temporariamente bloqueada por excesso de tentativas invalidas. Tente novamente mais tarde.");

        var senhaValida = await _gerenciadorDeUsuarios.CheckPasswordAsync(usuario, request.Senha);
        if (!senhaValida)
        {
            await _gerenciadorDeUsuarios.AccessFailedAsync(usuario);
            throw new ExcecaoNaoAutorizado("Credenciais invalidas.");
        }

        await _gerenciadorDeUsuarios.ResetAccessFailedCountAsync(usuario);
        _logger.LogInformation("Autenticacao concluida para usuario {UsuarioId}", usuario.Id);

        return await EmitirTokensAsync(usuario, request.DispositivoId, Guid.NewGuid(), retornarRefreshNoCorpo, cancellationToken);
    }

    public async Task<AutenticacaoResponse> RenovarTokenAsync(
        string refreshToken,
        string? dispositivoId,
        bool retornarRefreshNoCorpo,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new ExcecaoNaoAutorizado("Token de atualizacao ausente.");

        var agora = _relogio.GetUtcNow();
        var hash = GerarHashSha256(refreshToken);

        var tokenAtual = await _contexto.TokensDeAtualizacao
            .FirstOrDefaultAsync(t => t.HashToken == hash, cancellationToken);

        if (tokenAtual is null)
            throw new ExcecaoNaoAutorizado("Sessao invalida ou expirada.");

        // Deteccao de reutilizacao de refresh token ja rotacionado: revoga toda a familia por seguranca.
        if (tokenAtual.RevogadoEm is not null)
        {
            await RevogarFamiliaAsync(tokenAtual.UsuarioId, tokenAtual.FamiliaId, agora, cancellationToken);
            _logger.LogWarning(
                "Tentativa de reutilizacao de refresh token revogado detectada para usuario {UsuarioId} na familia {FamiliaId}.",
                tokenAtual.UsuarioId,
                tokenAtual.FamiliaId);
            throw new ExcecaoNaoAutorizado("Sessao encerrada por seguranca. Realize login novamente.");
        }

        if (!tokenAtual.EstaAtivo(agora))
            throw new ExcecaoNaoAutorizado("Sessao expirada. Realize login novamente.");

        var usuario = await _gerenciadorDeUsuarios.FindByIdAsync(tokenAtual.UsuarioId.ToString());
        if (usuario is null)
            throw new ExcecaoNaoAutorizado("Usuario nao encontrado.");

        var novoRefreshPlano = GerarRefreshTokenSeguro();
        var novoRefreshHash = GerarHashSha256(novoRefreshPlano);
        var expiraRefresh = agora.AddDays(_opcoesJwt.ExpiracaoRefreshTokenDias);

        tokenAtual.Revogar(agora, novoRefreshHash);

        var novoRegistro = new TokenDeAtualizacao(
            usuario.Id,
            tokenAtual.FamiliaId,
            string.IsNullOrWhiteSpace(dispositivoId) ? tokenAtual.DispositivoId : dispositivoId,
            novoRefreshHash,
            agora,
            expiraRefresh);

        await _contexto.TokensDeAtualizacao.AddAsync(novoRegistro, cancellationToken);
        await _contexto.SaveChangesAsync(cancellationToken);

        var (accessToken, accessExpiraEm) = GerarAccessToken(usuario, agora);

        return new AutenticacaoResponse(
            accessToken,
            accessExpiraEm,
            retornarRefreshNoCorpo ? novoRefreshPlano : null,
            expiraRefresh,
            usuario.ParaResponse());
    }

    public async Task LogoutAsync(Guid usuarioId, string? refreshToken, CancellationToken cancellationToken)
    {
        var agora = _relogio.GetUtcNow();

        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            var hash = GerarHashSha256(refreshToken);
            var token = await _contexto.TokensDeAtualizacao
                .FirstOrDefaultAsync(t => t.UsuarioId == usuarioId && t.HashToken == hash, cancellationToken);

            if (token is not null)
            {
                await RevogarFamiliaAsync(usuarioId, token.FamiliaId, agora, cancellationToken);
                return;
            }
        }

        var tokensAtivos = await _contexto.TokensDeAtualizacao
            .Where(t => t.UsuarioId == usuarioId && t.RevogadoEm == null)
            .ToListAsync(cancellationToken);

        foreach (var ativo in tokensAtivos)
            ativo.Revogar(agora);

        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task SolicitarRecuperacaoDeSenhaAsync(
        SolicitarRecuperacaoSenhaRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorSolicitarRecuperacao, request, cancellationToken);

        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var usuario = await _gerenciadorDeUsuarios.FindByEmailAsync(emailNormalizado);

        // Nunca revelar se o e-mail existe ou nao no sistema.
        if (usuario is null)
            return;

        var token = await _gerenciadorDeUsuarios.GeneratePasswordResetTokenAsync(usuario);
        await _servicoDeEmail.EnviarRecuperacaoDeSenhaAsync(emailNormalizado, usuario.Nome, token, cancellationToken);
    }

    public async Task RedefinirSenhaAsync(RedefinirSenhaRequest request, CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorRedefinir, request, cancellationToken);

        var emailNormalizado = request.Email.Trim().ToLowerInvariant();
        var usuario = await _gerenciadorDeUsuarios.FindByEmailAsync(emailNormalizado);
        if (usuario is null)
            throw new ExcecaoDeDominio("Nao foi possivel redefinir a senha com os dados informados.");

        var resultado = await _gerenciadorDeUsuarios.ResetPasswordAsync(usuario, request.Token, request.NovaSenha);
        if (!resultado.Succeeded)
            throw new ExcecaoDeDominio("Token de recuperacao invalido ou expirado.");

        var agora = _relogio.GetUtcNow();
        var tokensAtivos = await _contexto.TokensDeAtualizacao
            .Where(t => t.UsuarioId == usuario.Id && t.RevogadoEm == null)
            .ToListAsync(cancellationToken);

        foreach (var token in tokensAtivos)
            token.Revogar(agora);

        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task<UsuarioResumoResponse?> ObterPerfilAsync(Guid usuarioId, CancellationToken cancellationToken)
    {
        var usuario = await _contexto.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == usuarioId, cancellationToken);

        return usuario?.ParaResponse();
    }

    public async Task<UsuarioResumoResponse> AtualizarPerfilAsync(
        Guid usuarioId,
        AtualizarPerfilRequest request,
        CancellationToken cancellationToken)
    {
        var usuario = await _contexto.Users.FirstOrDefaultAsync(u => u.Id == usuarioId, cancellationToken)
            ?? throw new ExcecaoNaoEncontrado("Usuario nao encontrado.");

        usuario.AtualizarPerfil(request.Nome, request.FusoHorario, _relogio.GetUtcNow());
        await _contexto.SaveChangesAsync(cancellationToken);

        return usuario.ParaResponse();
    }

    private async Task CriarEstruturaInicialDoUsuarioAsync(
        Guid usuarioId,
        DateTimeOffset agora,
        CancellationToken cancellationToken)
    {
        var seqEspaco = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        var espacoPadrao = new EspacoDeTrabalho(
            Guid.NewGuid(),
            usuarioId,
            "Pessoal",
            "Espaco padrao de organizacao",
            "#2563EB",
            "folder-outline",
            ehPadrao: true,
            agora,
            seqEspaco);

        var seqQuadro = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        var quadroPadrao = new Quadro(
            Guid.NewGuid(),
            usuarioId,
            espacoPadrao.Id,
            "Quadro Principal",
            "Organize suas atividades por etapa",
            ehPadrao: true,
            agora,
            seqQuadro);

        var colunas = new[]
        {
            new Coluna(Guid.NewGuid(), usuarioId, quadroPadrao.Id, "A Fazer", 0, false, agora, await _contexto.ObterProximaSequenciaAsync(cancellationToken)),
            new Coluna(Guid.NewGuid(), usuarioId, quadroPadrao.Id, "Em Andamento", 1, false, agora, await _contexto.ObterProximaSequenciaAsync(cancellationToken)),
            new Coluna(Guid.NewGuid(), usuarioId, quadroPadrao.Id, "Concluido", 2, true, agora, await _contexto.ObterProximaSequenciaAsync(cancellationToken))
        };

        var preferencia = new PreferenciaVisual(
            usuarioId,
            agora,
            await _contexto.ObterProximaSequenciaAsync(cancellationToken));

        await _contexto.EspacosDeTrabalho.AddAsync(espacoPadrao, cancellationToken);
        await _contexto.Quadros.AddAsync(quadroPadrao, cancellationToken);
        await _contexto.Colunas.AddRangeAsync(colunas, cancellationToken);
        await _contexto.PreferenciasVisuais.AddAsync(preferencia, cancellationToken);
        await _contexto.SaveChangesAsync(cancellationToken);
    }

    private async Task<AutenticacaoResponse> EmitirTokensAsync(
        Usuario usuario,
        string? dispositivoId,
        Guid familiaId,
        bool retornarRefreshNoCorpo,
        CancellationToken cancellationToken)
    {
        var agora = _relogio.GetUtcNow();
        var (accessToken, accessExpiraEm) = GerarAccessToken(usuario, agora);

        var refreshPlano = GerarRefreshTokenSeguro();
        var refreshHash = GerarHashSha256(refreshPlano);
        var expiraRefresh = agora.AddDays(_opcoesJwt.ExpiracaoRefreshTokenDias);

        var registro = new TokenDeAtualizacao(
            usuario.Id,
            familiaId,
            string.IsNullOrWhiteSpace(dispositivoId) ? "web" : dispositivoId,
            refreshHash,
            agora,
            expiraRefresh);

        await _contexto.TokensDeAtualizacao.AddAsync(registro, cancellationToken);
        await _contexto.SaveChangesAsync(cancellationToken);

        return new AutenticacaoResponse(
            accessToken,
            accessExpiraEm,
            retornarRefreshNoCorpo ? refreshPlano : null,
            expiraRefresh,
            usuario.ParaResponse());
    }

    private (string Token, DateTimeOffset ExpiraEm) GerarAccessToken(Usuario usuario, DateTimeOffset agora)
    {
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opcoesJwt.ChaveSecreta));
        var credenciais = new SigningCredentials(chave, SecurityAlgorithms.HmacSha256);
        var expiraEm = agora.AddMinutes(_opcoesJwt.ExpiracaoAccessTokenMinutos);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, usuario.Email ?? string.Empty),
            new Claim("nome", usuario.Nome),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var jwt = new JwtSecurityToken(
            issuer: _opcoesJwt.Emissor,
            audience: _opcoesJwt.Audiencia,
            claims: claims,
            notBefore: agora.UtcDateTime,
            expires: expiraEm.UtcDateTime,
            signingCredentials: credenciais);

        return (new JwtSecurityTokenHandler().WriteToken(jwt), expiraEm);
    }

    private async Task RevogarFamiliaAsync(
        Guid usuarioId,
        Guid familiaId,
        DateTimeOffset agora,
        CancellationToken cancellationToken)
    {
        var familia = await _contexto.TokensDeAtualizacao
            .Where(t => t.UsuarioId == usuarioId && t.FamiliaId == familiaId && t.RevogadoEm == null)
            .ToListAsync(cancellationToken);

        foreach (var item in familia)
            item.Revogar(agora);

        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public static string GerarRefreshTokenSeguro()
    {
        var bytes = RandomNumberGenerator.GetBytes(64);
        return Convert.ToBase64String(bytes);
    }

    public static string GerarHashSha256(string valor)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(valor));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
}
