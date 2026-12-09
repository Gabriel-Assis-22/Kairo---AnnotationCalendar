using FluentValidation;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Comum.Paginacao;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Anotacoes;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Mapeadores;
using Kairo.Core.Validacoes;

namespace Kairo.Core.Servicos;

public sealed class ServicoDeAnotacoes : IServicoDeAnotacoes
{
    private readonly IRepositorioDeAnotacoes _repositorio;
    private readonly IRepositorioDeEspacosDeTrabalho _repositorioEspacos;
    private readonly KairoDbContext _contexto;
    private readonly TimeProvider _relogio;
    private readonly IValidator<CriarAnotacaoRequest> _validadorCriacao;
    private readonly IValidator<AtualizarAnotacaoRequest> _validadorAtualizacao;

    public ServicoDeAnotacoes(
        IRepositorioDeAnotacoes repositorio,
        IRepositorioDeEspacosDeTrabalho repositorioEspacos,
        KairoDbContext contexto,
        TimeProvider relogio,
        IValidator<CriarAnotacaoRequest> validadorCriacao,
        IValidator<AtualizarAnotacaoRequest> validadorAtualizacao)
    {
        _repositorio = repositorio;
        _repositorioEspacos = repositorioEspacos;
        _contexto = contexto;
        _relogio = relogio;
        _validadorCriacao = validadorCriacao;
        _validadorAtualizacao = validadorAtualizacao;
    }

    public async Task<ResultadoPaginado<AnotacaoResponse>> ObterPaginadasAsync(
        Guid usuarioId,
        FiltroDeAnotacoesRequest filtro,
        CancellationToken cancellationToken)
    {
        var paginadas = await _repositorio.ObterPaginadasAsync(usuarioId, filtro, cancellationToken);
        var itens = paginadas.Itens.Select(a => a.ParaResponse()).ToList();
        return new ResultadoPaginado<AnotacaoResponse>(itens, paginadas.Pagina, paginadas.TamanhoPagina, paginadas.TotalDeItens);
    }

    public async Task<AnotacaoResponse?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var anotacao = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: false, cancellationToken);
        return anotacao?.ParaResponse();
    }

    public async Task<AnotacaoResponse> CriarAsync(
        Guid usuarioId,
        CriarAnotacaoRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorCriacao, request, cancellationToken);

        var espacoExiste = await _repositorioEspacos.ExisteAtivoAsync(usuarioId, request.EspacoDeTrabalhoId, cancellationToken);
        if (!espacoExiste)
            throw new ExcecaoNaoEncontrado("Espaco de trabalho nao encontrado.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        var anotacao = new Anotacao(
            request.Id ?? Guid.NewGuid(),
            usuarioId,
            request.EspacoDeTrabalhoId,
            request.Titulo,
            request.Conteudo,
            _relogio.GetUtcNow(),
            sequencia);

        await _repositorio.AdicionarAsync(anotacao, cancellationToken);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return anotacao.ParaResponse();
    }

    public async Task<AnotacaoResponse?> AtualizarAsync(
        Guid usuarioId,
        Guid id,
        AtualizarAnotacaoRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorAtualizacao, request, cancellationToken);

        var anotacao = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (anotacao is null)
            return null;

        if (request.VersaoEsperada.HasValue && request.VersaoEsperada.Value != anotacao.Versao)
            throw new ExcecaoDeConflito("A anotacao foi modificada em outro dispositivo.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        anotacao.Atualizar(request.Titulo, request.Conteudo, _relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return anotacao.ParaResponse();
    }

    public async Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var anotacao = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (anotacao is null)
            return false;

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        anotacao.ExcluirLogicamente(_relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return true;
    }
}
