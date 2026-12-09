using FluentValidation;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Comum.Paginacao;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Tarefas;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Mapeadores;
using Kairo.Core.Validacoes;

namespace Kairo.Core.Servicos;

public sealed class ServicoDeTarefas : IServicoDeTarefas
{
    private readonly IRepositorioDeTarefas _repositorio;
    private readonly IRepositorioDeEspacosDeTrabalho _repositorioEspacos;
    private readonly IRepositorioDeEtiquetas _repositorioEtiquetas;
    private readonly IRepositorioDeQuadros _repositorioQuadros;
    private readonly KairoDbContext _contexto;
    private readonly TimeProvider _relogio;
    private readonly IValidator<CriarTarefaRequest> _validadorCriacao;
    private readonly IValidator<AtualizarTarefaRequest> _validadorAtualizacao;

    public ServicoDeTarefas(
        IRepositorioDeTarefas repositorio,
        IRepositorioDeEspacosDeTrabalho repositorioEspacos,
        IRepositorioDeEtiquetas repositorioEtiquetas,
        IRepositorioDeQuadros repositorioQuadros,
        KairoDbContext contexto,
        TimeProvider relogio,
        IValidator<CriarTarefaRequest> validadorCriacao,
        IValidator<AtualizarTarefaRequest> validadorAtualizacao)
    {
        _repositorio = repositorio;
        _repositorioEspacos = repositorioEspacos;
        _repositorioEtiquetas = repositorioEtiquetas;
        _repositorioQuadros = repositorioQuadros;
        _contexto = contexto;
        _relogio = relogio;
        _validadorCriacao = validadorCriacao;
        _validadorAtualizacao = validadorAtualizacao;
    }

    public async Task<ResultadoPaginado<TarefaResponse>> ObterPaginadasAsync(
        Guid usuarioId,
        FiltroDeTarefasRequest filtro,
        CancellationToken cancellationToken)
    {
        var paginadas = await _repositorio.ObterPaginadasAsync(usuarioId, filtro, cancellationToken);
        var itens = paginadas.Itens.Select(t => t.ParaResponse()).ToList();
        return new ResultadoPaginado<TarefaResponse>(itens, paginadas.Pagina, paginadas.TamanhoPagina, paginadas.TotalDeItens);
    }

    public async Task<TarefaResponse?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: false, cancellationToken);
        return tarefa?.ParaResponse();
    }

    public async Task<TarefaResponse> CriarAsync(
        Guid usuarioId,
        CriarTarefaRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorCriacao, request, cancellationToken);

        var espacoExiste = await _repositorioEspacos.ExisteAtivoAsync(usuarioId, request.EspacoDeTrabalhoId, cancellationToken);
        if (!espacoExiste)
            throw new ExcecaoNaoEncontrado("Espaco de trabalho nao encontrado.");

        if (request.QuadroId.HasValue && request.ColunaId.HasValue)
        {
            var coluna = await _repositorioQuadros.ObterColunaPorIdAsync(
                usuarioId, request.QuadroId.Value, request.ColunaId.Value, cancellationToken);
            if (coluna is null)
                throw new ExcecaoNaoEncontrado("Coluna do quadro nao encontrada.");
        }

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        var tarefa = new Tarefa(
            request.Id ?? Guid.NewGuid(),
            usuarioId,
            request.EspacoDeTrabalhoId,
            request.Titulo,
            request.Descricao,
            request.DataDeInicio,
            request.DataDePrazo,
            request.PrazoTemHorario,
            request.Prioridade,
            request.QuadroId,
            request.ColunaId,
            request.Posicao,
            _relogio.GetUtcNow(),
            sequencia);

        if (request.EtiquetasIds is { Count: > 0 })
        {
            var validas = await _repositorioEtiquetas.FiltrarIdsValidosAsync(usuarioId, request.EtiquetasIds, cancellationToken);
            tarefa.DefinirEtiquetas(validas);
        }

        await _repositorio.AdicionarAsync(tarefa, cancellationToken);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return tarefa.ParaResponse();
    }

    public async Task<TarefaResponse?> AtualizarAsync(
        Guid usuarioId,
        Guid id,
        AtualizarTarefaRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorAtualizacao, request, cancellationToken);

        var tarefa = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (tarefa is null)
            return null;

        if (request.VersaoEsperada.HasValue && request.VersaoEsperada.Value != tarefa.Versao)
            throw new ExcecaoDeConflito("A tarefa foi atualizada em outro dispositivo.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        tarefa.Atualizar(
            request.Titulo,
            request.Descricao,
            request.DataDeInicio,
            request.DataDePrazo,
            request.PrazoTemHorario,
            request.Prioridade,
            request.Situacao,
            request.QuadroId,
            request.ColunaId,
            request.Posicao,
            _relogio.GetUtcNow(),
            sequencia);

        if (request.EtiquetasIds is not null)
        {
            var validas = await _repositorioEtiquetas.FiltrarIdsValidosAsync(usuarioId, request.EtiquetasIds, cancellationToken);
            tarefa.DefinirEtiquetas(validas);
        }

        await _repositorio.SalvarAlteracoesAsync(cancellationToken);
        return tarefa.ParaResponse();
    }

    public async Task<TarefaResponse?> MarcarComoConcluidaAsync(
        Guid usuarioId,
        Guid id,
        CancellationToken cancellationToken)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (tarefa is null)
            return null;

        Guid? colunaConclusaoId = null;
        if (tarefa.QuadroId.HasValue)
        {
            var quadro = await _repositorioQuadros.ObterPorIdAsync(usuarioId, tarefa.QuadroId.Value, rastrear: false, cancellationToken);
            colunaConclusaoId = quadro?.Colunas.FirstOrDefault(c => !c.Excluida && c.EhColunaDeConclusao)?.Id;
        }

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        tarefa.MarcarComoConcluida(_relogio.GetUtcNow(), sequencia, colunaConclusaoId);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return tarefa.ParaResponse();
    }

    public async Task<TarefaResponse?> ReabrirAsync(
        Guid usuarioId,
        Guid id,
        CancellationToken cancellationToken)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (tarefa is null)
            return null;

        Guid? colunaInicialId = null;
        if (tarefa.QuadroId.HasValue)
        {
            var quadro = await _repositorioQuadros.ObterPorIdAsync(usuarioId, tarefa.QuadroId.Value, rastrear: false, cancellationToken);
            colunaInicialId = quadro?.Colunas
                .Where(c => !c.Excluida && !c.EhColunaDeConclusao)
                .OrderBy(c => c.Posicao)
                .FirstOrDefault()?.Id;
        }

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        tarefa.Reabrir(_relogio.GetUtcNow(), sequencia, colunaInicialId);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return tarefa.ParaResponse();
    }

    public async Task<TarefaResponse?> MoverNoQuadroAsync(
        Guid usuarioId,
        Guid id,
        MoverTarefaQuadroRequest request,
        CancellationToken cancellationToken)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (tarefa is null)
            return null;

        if (request.VersaoEsperada.HasValue && request.VersaoEsperada.Value != tarefa.Versao)
            throw new ExcecaoDeConflito("A tarefa foi alterada antes da movimentacao.");

        var coluna = await _repositorioQuadros.ObterColunaPorIdAsync(usuarioId, request.QuadroId, request.ColunaId, cancellationToken);
        if (coluna is null)
            throw new ExcecaoNaoEncontrado("Coluna de destino nao encontrada.");

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        tarefa.MoverNoQuadro(
            request.QuadroId,
            request.ColunaId,
            request.NovaPosicao,
            coluna.EhColunaDeConclusao,
            _relogio.GetUtcNow(),
            sequencia);

        await _repositorio.SalvarAlteracoesAsync(cancellationToken);
        return tarefa.ParaResponse();
    }

    public async Task<bool> ExcluirAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        var tarefa = await _repositorio.ObterPorIdAsync(usuarioId, id, rastrear: true, cancellationToken);
        if (tarefa is null)
            return false;

        var sequencia = await _contexto.ObterProximaSequenciaAsync(cancellationToken);
        tarefa.ExcluirLogicamente(_relogio.GetUtcNow(), sequencia);
        await _repositorio.SalvarAlteracoesAsync(cancellationToken);

        return true;
    }
}
