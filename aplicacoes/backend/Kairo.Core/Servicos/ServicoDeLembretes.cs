using FluentValidation;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Comum.Paginacao;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Lembretes;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Mapeadores;
using Kairo.Core.Validacoes;

namespace Kairo.Core.Servicos;

public sealed class ServicoDeLembretes : IServicoDeLembretes
{
    private readonly IRepositorioDeLembretes _repositorio;
    private readonly IRepositorioDeEspacosDeTrabalho _repositorioEspacos;
    private readonly KairoDbContext _contexto;
    private readonly TimeProvider _relogio;
    private readonly IValidator<CriarLembreteRequest> _validadorCriacao;
    private readonly IValidator<AtualizarLembreteRequest> _validadorAtualizacao;

    public ServicoDeLembretes(
        IRepositorioDeLembretes repositorio,
        IRepositorioDeEspacosDeTrabalho repositorioEspacos,
        KairoDbContext contexto,
        TimeProvider relogio,
        IValidator<CriarLembreteRequest> validadorCriacao,
        IValidator<AtualizarLembreteRequest> validadorAtualizacao)
    {
        _repositorio = repositorio;
        _repositorioEspacos = repositorioEspacos;
        _contexto = contexto;
        _relogio = relogio;
        _validadorCriacao = validadorCriacao;
        _validadorAtualizacao = validadorAtualizacao;
    }

    public async Task<ResultadoPaginado<LembreteResponse>> ObterPaginadosAsync(
        Guid usuarioId,
        FiltroDeLembretesRequest filtro,
        CancellationToken cancellationToken)
    {
        var paginados = await _repositorio.ObterPaginadosAsync(usuarioId, filtro, cancellationToken);
        var itens = paginados.Itens.Select(l => l.ParaResponse()).ToList();
        return new ResultadoPaginado<LembreteResponse>(itens, paginados.Pagina, paginados.TamanhoPagina, paginados.TotalDeItens);
    }

    public async Task<LembreteResponse?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var lembrete = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: false, cancellationToken);
        return lembrete?.ParaResponse();
    }

    public async Task<LembreteResponse> CriarAsync(
        Guid usuarioId,
        CriarLembreteRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorCriacao, request, cancellationToken);

        var espacoExiste = await _repositorioEspacos.ExisteAtivoAsync(usuarioId, request.EspacoDeTrabalhoId, cancellationToken);
        if (!espacoExiste)
            throw new ExcecaoNaoEncontrado("Espaco de trabalho nao encontrado.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        var lembrete = new Lembrete(
            request.Id ?? Guid.NewGuid(),
            usuarioId,
            request.EspacoDeTrabalhoId,
            request.TipoAlvo,
            request.AlvoId,
            request.Titulo,
            request.DataHoraDisparo,
            request.Canal,
            _relogio.GetUtcNow(),
            sequencia);

        await _repositorio.AdicionarAsync(lembrete, cancellationToken);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return lembrete.ParaResponse();
    }

    public async Task<LembreteResponse?> AtualizarAsync(
        Guid usuarioId,
        Guid id,
        AtualizarLembreteRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorAtualizacao, request, cancellationToken);

        var lembrete = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (lembrete is null)
            return null;

        if (request.VersaoEsperada.HasValue && request.VersaoEsperada.Value != lembrete.Versao)
            throw new ExcecaoDeConflito("O lembrete foi alterado em outro dispositivo.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        lembrete.Atualizar(
            request.Titulo,
            request.DataHoraDisparo,
            request.Canal,
            request.Ativo,
            _relogio.GetUtcNow(),
            sequencia);

        await _repositorio.SalvarAlteracoesAsync(cancellationToken);
        return lembrete.ParaResponse();
    }

    public async Task<LembreteResponse?> MarcarComoDisparadoAsync(
        Guid usuarioId,
        Guid id,
        CancellationToken cancellationToken)
    {
        var lembrete = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (lembrete is null)
            return null;

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        lembrete.MarcarComoDisparado(_relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return lembrete.ParaResponse();
    }

    public async Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var lembrete = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (lembrete is null)
            return false;

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        lembrete.ExcluirLogicamente(_relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return true;
    }
}
