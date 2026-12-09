using FluentValidation;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.EspacosDeTrabalho;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Mapeadores;
using Kairo.Core.Validacoes;

namespace Kairo.Core.Servicos;

public sealed class ServicoDeEspacosDeTrabalho : IServicoDeEspacosDeTrabalho
{
    private readonly IRepositorioDeEspacosDeTrabalho _repositorio;
    private readonly KairoDbContext _contexto;
    private readonly TimeProvider _relogio;
    private readonly IValidator<CriarEspacoDeTrabalhoRequest> _validadorCriacao;
    private readonly IValidator<AtualizarEspacoDeTrabalhoRequest> _validadorAtualizacao;

    public ServicoDeEspacosDeTrabalho(
        IRepositorioDeEspacosDeTrabalho repositorio,
        KairoDbContext contexto,
        TimeProvider relogio,
        IValidator<CriarEspacoDeTrabalhoRequest> validadorCriacao,
        IValidator<AtualizarEspacoDeTrabalhoRequest> validadorAtualizacao)
    {
        _repositorio = repositorio;
        _contexto = contexto;
        _relogio = relogio;
        _validadorCriacao = validadorCriacao;
        _validadorAtualizacao = validadorAtualizacao;
    }

    public async Task<IReadOnlyList<EspacoDeTrabalhoResponse>> ObterTodosAsync(
        Guid usuarioId,
        CancellationToken cancellationToken)
    {
        var espacos = await _repositorio.ObterTodosAsync(usuarioId, cancellationToken);
        return espacos.Select(e => e.ParaResponse()).ToList();
    }

    public async Task<EspacoDeTrabalhoResponse?> ObterPorIdAsync(
        Guid usuarioId,
        Guid id,
        CancellationToken cancellationToken)
    {
        var espaco = await _repositorio.ObterPorIdAsync(usuarioId, id, cancellationToken);
        return espaco?.ParaResponse();
    }

    public async Task<EspacoDeTrabalhoResponse> CriarAsync(
        Guid usuarioId,
        CriarEspacoDeTrabalhoRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorCriacao, request, cancellationToken);

        var agora = _relogio.GetUtcNow();
        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);

        var espaco = new EspacoDeTrabalho(
            request.Id ?? Guid.NewGuid(),
            usuarioId,
            request.Nome,
            request.Descricao,
            request.Cor,
            request.Icone,
            ehPadrao: false,
            agora,
            sequencia);

        await _repositorio.AdicionarAsync(espaco, cancellationToken);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return espaco.ParaResponse();
    }

    public async Task<EspacoDeTrabalhoResponse?> AtualizarAsync(
        Guid usuarioId,
        Guid id,
        AtualizarEspacoDeTrabalhoRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorAtualizacao, request, cancellationToken);

        var espaco = await _repositorio.ObterPorIdAsync(usuarioId, id, cancellationToken);
        if (espaco is null)
            return null;

        if (request.VersaoEsperada.HasValue && request.VersaoEsperada.Value != espaco.Versao)
            throw new ExcecaoDeConflito("O espaco de trabalho foi alterado por outro dispositivo.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        espaco.Atualizar(request.Nome, request.Descricao, request.Cor, request.Icone, _relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return espaco.ParaResponse();
    }

    public async Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var espaco = await _repositorio.ObterPorIdAsync(usuarioId, id, cancellationToken);
        if (espaco is null)
            return false;

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        espaco.ExcluirLogicamente(_relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return true;
    }
}
