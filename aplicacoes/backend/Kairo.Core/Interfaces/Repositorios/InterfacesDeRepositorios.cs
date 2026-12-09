using Kairo.Core.Comum.Paginacao;
using Kairo.Core.DTOs.Anotacoes;
using Kairo.Core.DTOs.Compromissos;
using Kairo.Core.DTOs.Lembretes;
using Kairo.Core.DTOs.Tarefas;
using Kairo.Core.Entidades;
using Kairo.Core.Enumeradores;

namespace Kairo.Core.Interfaces.Repositorios;

public interface IRepositorioDeEspacosDeTrabalho
{
    Task<IReadOnlyList<EspacoDeTrabalho>> ObterTodosAsync(Guid usuarioId, CancellationToken cancellationToken);
    Task<EspacoDeTrabalho?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<bool> ExisteAtivoAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task AdicionarAsync(EspacoDeTrabalho espaco, CancellationToken cancellationToken);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}

public interface IRepositorioDeTarefas
{
    Task<ResultadoPaginado<Tarefa>> ObterPaginadasAsync(Guid usuarioId, FiltroDeTarefasRequest filtro, CancellationToken cancellationToken);
    Task<Tarefa?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken);
    Task AdicionarAsync(Tarefa tarefa, CancellationToken cancellationToken);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}

public interface IRepositorioDeEtiquetas
{
    Task<IReadOnlyList<Etiqueta>> ObterTodasAsync(Guid usuarioId, Guid? espacoDeTrabalhoId, CancellationToken cancellationToken);
    Task<Etiqueta?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Guid>> FiltrarIdsValidosAsync(Guid usuarioId, IEnumerable<Guid> ids, CancellationToken cancellationToken);
    Task AdicionarAsync(Etiqueta etiqueta, CancellationToken cancellationToken);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}

public interface IRepositorioDeQuadros
{
    Task<IReadOnlyList<Quadro>> ObterTodosAsync(Guid usuarioId, Guid? espacoDeTrabalhoId, CancellationToken cancellationToken);
    Task<Quadro?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken);
    Task<Coluna?> ObterColunaPorIdAsync(Guid usuarioId, Guid quadroId, Guid colunaId, CancellationToken cancellationToken);
    Task AdicionarAsync(Quadro quadro, CancellationToken cancellationToken);
    Task AdicionarColunaAsync(Coluna coluna, CancellationToken cancellationToken);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}

public interface IRepositorioDeCompromissos
{
    Task<ResultadoPaginado<Compromisso>> ObterPaginadosAsync(Guid usuarioId, FiltroDeCompromissosRequest filtro, CancellationToken cancellationToken);
    Task<Compromisso?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken);
    Task AdicionarAsync(Compromisso compromisso, CancellationToken cancellationToken);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}

public interface IRepositorioDeAnotacoes
{
    Task<ResultadoPaginado<Anotacao>> ObterPaginadasAsync(Guid usuarioId, FiltroDeAnotacoesRequest filtro, CancellationToken cancellationToken);
    Task<Anotacao?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken);
    Task AdicionarAsync(Anotacao anotacao, CancellationToken cancellationToken);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}

public interface IRepositorioDeLembretes
{
    Task<ResultadoPaginado<Lembrete>> ObterPaginadosAsync(Guid usuarioId, FiltroDeLembretesRequest filtro, CancellationToken cancellationToken);
    Task<Lembrete?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken);
    Task AdicionarAsync(Lembrete lembrete, CancellationToken cancellationToken);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}

public interface IRepositorioDeAnexos
{
    Task<IReadOnlyList<Anexo>> ObterPorAlvoAsync(Guid usuarioId, TipoAlvoAnexo tipoAlvo, Guid alvoId, CancellationToken cancellationToken);
    Task<Anexo?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken);
    Task AdicionarAsync(Anexo anexo, CancellationToken cancellationToken);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}

public interface IRepositorioDePreferenciasVisuais
{
    Task<PreferenciaVisual?> ObterPorUsuarioAsync(Guid usuarioId, bool rastrear, CancellationToken cancellationToken);
    Task AdicionarAsync(PreferenciaVisual preferencia, CancellationToken cancellationToken);
    Task SalvarAlteracoesAsync(CancellationToken cancellationToken);
}
