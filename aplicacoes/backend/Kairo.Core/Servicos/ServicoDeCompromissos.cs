using FluentValidation;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Comum.Paginacao;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Compromissos;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Mapeadores;
using Kairo.Core.Validacoes;

namespace Kairo.Core.Servicos;

public sealed class ServicoDeCompromissos : IServicoDeCompromissos
{
    private readonly IRepositorioDeCompromissos _repositorio;
    private readonly IRepositorioDeEspacosDeTrabalho _repositorioEspacos;
    private readonly KairoDbContext _contexto;
    private readonly TimeProvider _relogio;
    private readonly IValidator<CriarCompromissoRequest> _validadorCriacao;
    private readonly IValidator<AtualizarCompromissoRequest> _validadorAtualizacao;

    public ServicoDeCompromissos(
        IRepositorioDeCompromissos repositorio,
        IRepositorioDeEspacosDeTrabalho repositorioEspacos,
        KairoDbContext contexto,
        TimeProvider relogio,
        IValidator<CriarCompromissoRequest> validadorCriacao,
        IValidator<AtualizarCompromissoRequest> validadorAtualizacao)
    {
        _repositorio = repositorio;
        _repositorioEspacos = repositorioEspacos;
        _contexto = contexto;
        _relogio = relogio;
        _validadorCriacao = validadorCriacao;
        _validadorAtualizacao = validadorAtualizacao;
    }

    public async Task<ResultadoPaginado<CompromissoResponse>> ObterPaginadosAsync(
        Guid usuarioId,
        FiltroDeCompromissosRequest filtro,
        CancellationToken cancellationToken)
    {
        var paginados = await _repositorio.ObterPaginadosAsync(usuarioId, filtro, cancellationToken);
        var itens = paginados.Itens.Select(c => c.ParaResponse()).ToList();
        return new ResultadoPaginado<CompromissoResponse>(itens, paginados.Pagina, paginados.TamanhoPagina, paginados.TotalDeItens);
    }

    public async Task<CompromissoResponse?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var compromisso = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: false, cancellationToken);
        return compromisso?.ParaResponse();
    }

    public async Task<CompromissoResponse> CriarAsync(
        Guid usuarioId,
        CriarCompromissoRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorCriacao, request, cancellationToken);

        var espacoExiste = await _repositorioEspacos.ExisteAtivoAsync(usuarioId, request.EspacoDeTrabalhoId, cancellationToken);
        if (!espacoExiste)
            throw new ExcecaoNaoEncontrado("Espaco de trabalho nao encontrado.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        var compromisso = new Compromisso(
            request.Id ?? Guid.NewGuid(),
            usuarioId,
            request.EspacoDeTrabalhoId,
            request.Titulo,
            request.Descricao,
            request.DataDeInicio,
            request.DataDeFim,
            request.DiaInteiro,
            request.Local,
            _relogio.GetUtcNow(),
            sequencia);

        await _repositorio.AdicionarAsync(compromisso, cancellationToken);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return compromisso.ParaResponse();
    }

    public async Task<CompromissoResponse?> AtualizarAsync(
        Guid usuarioId,
        Guid id,
        AtualizarCompromissoRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorAtualizacao, request, cancellationToken);

        var compromisso = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (compromisso is null)
            return null;

        if (request.VersaoEsperada.HasValue && request.VersaoEsperada.Value != compromisso.Versao)
            throw new ExcecaoDeConflito("O compromisso foi alterado em outro dispositivo.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        compromisso.Atualizar(
            request.Titulo,
            request.Descricao,
            request.DataDeInicio,
            request.DataDeFim,
            request.DiaInteiro,
            request.Local,
            _relogio.GetUtcNow(),
            sequencia);

        await _repositorio.SalvarAlteracoesAsync(cancellationToken);
        return compromisso.ParaResponse();
    }

    public async Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var compromisso = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (compromisso is null)
            return false;

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        compromisso.ExcluirLogicamente(_relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return true;
    }
}
