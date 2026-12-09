using FluentValidation;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Quadros;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Mapeadores;
using Kairo.Core.Validacoes;

namespace Kairo.Core.Servicos;

public sealed class ServicoDeQuadros : IServicoDeQuadros
{
    private readonly IRepositorioDeQuadros _repositorio;
    private readonly IRepositorioDeEspacosDeTrabalho _repositorioEspacos;
    private readonly KairoDbContext _contexto;
    private readonly TimeProvider _relogio;
    private readonly IValidator<CriarQuadroRequest> _validadorQuadroCriacao;
    private readonly IValidator<AtualizarQuadroRequest> _validadorQuadroAtualizacao;
    private readonly IValidator<CriarColunaRequest> _validadorColunaCriacao;
    private readonly IValidator<AtualizarColunaRequest> _validadorColunaAtualizacao;

    public ServicoDeQuadros(
        IRepositorioDeQuadros repositorio,
        IRepositorioDeEspacosDeTrabalho repositorioEspacos,
        KairoDbContext contexto,
        TimeProvider relogio,
        IValidator<CriarQuadroRequest> validadorQuadroCriacao,
        IValidator<AtualizarQuadroRequest> validadorQuadroAtualizacao,
        IValidator<CriarColunaRequest> validadorColunaCriacao,
        IValidator<AtualizarColunaRequest> validadorColunaAtualizacao)
    {
        _repositorio = repositorio;
        _repositorioEspacos = repositorioEspacos;
        _contexto = contexto;
        _relogio = relogio;
        _validadorQuadroCriacao = validadorQuadroCriacao;
        _validadorQuadroAtualizacao = validadorQuadroAtualizacao;
        _validadorColunaCriacao = validadorColunaCriacao;
        _validadorColunaAtualizacao = validadorColunaAtualizacao;
    }

    public async Task<IReadOnlyList<QuadroResponse>> ObterTodosAsync(
        Guid usuarioId,
        Guid? espacoDeTrabalhoId,
        CancellationToken cancellationToken)
    {
        var quadros = await _repositorio.ObterTodosAsync(usuarioId, espacoDeTrabalhoId, cancellationToken);
        return quadros.Select(q => q.ParaResponse()).ToList();
    }

    public async Task<QuadroResponse?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var quadro = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: false, cancellationToken);
        return quadro?.ParaResponse();
    }

    public async Task<QuadroResponse> CriarAsync(
        Guid usuarioId,
        CriarQuadroRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorQuadroCriacao, request, cancellationToken);

        var espacoExiste = await _repositorioEspacos.ExisteAtivoAsync(usuarioId, request.EspacoDeTrabalhoId, cancellationToken);
        if (!espacoExiste)
            throw new ExcecaoNaoEncontrado("Espaco de trabalho nao encontrado.");

        var agora = _relogio.GetUtcNow();
        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);

        var quadro = new Quadro(
            request.Id ?? Guid.NewGuid(),
            usuarioId,
            request.EspacoDeTrabalhoId,
            request.Nome,
            request.Descricao,
            ehPadrao: false,
            agora,
            sequencia);

        await _repositorio.AdicionarAsync(quadro, cancellationToken);

        var colunasIniciais = new[]
        {
            new Coluna(Guid.NewGuid(), usuarioId, quadro.Id, "A Fazer", 0, false, agora, await _contexto.ObterProximaSequenciaAsync(cancellationToken)),
            new Coluna(Guid.NewGuid(), usuarioId, quadro.Id, "Em Andamento", 1, false, agora, await _contexto.ObterProximaSequenciaAsync(cancellationToken)),
            new Coluna(Guid.NewGuid(), usuarioId, quadro.Id, "Concluido", 2, true, agora, await _contexto.ObterProximaSequenciaAsync(cancellationToken))
        };

        foreach (var coluna in colunasIniciais)
            await _repositorio.AdicionarColunaAsync(coluna, cancellationToken);

        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        var criado = await _repositorio.ObterPorIdAsync(usuarioId, quadro.Id, rastrear: false, cancellationToken);
        return criado!.ParaResponse();
    }

    public async Task<QuadroResponse?> AtualizarAsync(
        Guid usuarioId,
        Guid id,
        AtualizarQuadroRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorQuadroAtualizacao, request, cancellationToken);

        var quadro = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (quadro is null)
            return null;

        if (request.VersaoEsperada.HasValue && request.VersaoEsperada.Value != quadro.Versao)
            throw new ExcecaoDeConflito("O quadro foi alterado em outro dispositivo.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        quadro.Atualizar(request.Nome, request.Descricao, _relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return quadro.ParaResponse();
    }

    public async Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var quadro = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (quadro is null)
            return false;

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        quadro.ExcluirLogicamente(_relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return true;
    }

    public async Task<ColunaResponse> AdicionarColunaAsync(
        Guid usuarioId,
        Guid quadroId,
        CriarColunaRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorColunaCriacao, request, cancellationToken);

        var quadro = await _repositorio.ObterPorIdAsync(usuarioId, quadroId, rastrear: false, cancellationToken);
        if (quadro is null)
            throw new ExcecaoNaoEncontrado("Quadro nao encontrado.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        var coluna = new Coluna(
            request.Id ?? Guid.NewGuid(),
            usuarioId,
            quadroId,
            request.Nome,
            request.Posicao,
            request.EhColunaDeConclusao,
            _relogio.GetUtcNow(),
            sequencia);

        await _repositorio.AdicionarColunaAsync(coluna, cancellationToken);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return coluna.ParaResponse();
    }

    public async Task<ColunaResponse?> AtualizarColunaAsync(
        Guid usuarioId,
        Guid quadroId,
        Guid colunaId,
        AtualizarColunaRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorColunaAtualizacao, request, cancellationToken);

        var coluna = await _repositorio.ObterColunaPorIdAsync(usuarioId, quadroId, colunaId, cancellationToken);
        if (coluna is null)
            return null;

        if (request.VersaoEsperada.HasValue && request.VersaoEsperada.Value != coluna.Versao)
            throw new ExcecaoDeConflito("A coluna foi alterada em outro dispositivo.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        coluna.Atualizar(request.Nome, request.Posicao, request.EhColunaDeConclusao, _relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return coluna.ParaResponse();
    }

    public async Task<bool> ExcluirColunaAsync(
        Guid usuarioId,
        Guid quadroId,
        Guid colunaId,
        CancellationToken cancellationToken)
    {
        var coluna = await _repositorio.ObterColunaPorIdAsync(usuarioId, quadroId, colunaId, cancellationToken);
        if (coluna is null)
            return false;

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        coluna.ExcluirLogicamente(_relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return true;
    }
}
