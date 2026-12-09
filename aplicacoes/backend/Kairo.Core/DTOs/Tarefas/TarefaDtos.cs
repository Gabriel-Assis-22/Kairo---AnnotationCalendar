using Kairo.Core.Comum.Paginacao;
using Kairo.Core.Enumeradores;

namespace Kairo.Core.DTOs.Tarefas;

public sealed class FiltroDeTarefasRequest : FiltroPaginado
{
    public Guid? EspacoDeTrabalhoId { get; set; }
    public SituacaoTarefa? Situacao { get; set; }
    public PrioridadeTarefa? Prioridade { get; set; }
    public Guid? EtiquetaId { get; set; }
    public Guid? QuadroId { get; set; }
    public string? Busca { get; set; }
    public DateTimeOffset? PrazoAte { get; set; }
    public string? OrdenarPor { get; set; }
    public bool OrdemDecrescente { get; set; }
}

public sealed record CriarTarefaRequest(
    Guid? Id,
    Guid EspacoDeTrabalhoId,
    string Titulo,
    string? Descricao,
    DateTimeOffset? DataDeInicio,
    DateTimeOffset? DataDePrazo,
    bool PrazoTemHorario,
    PrioridadeTarefa Prioridade,
    Guid? QuadroId,
    Guid? ColunaId,
    int Posicao,
    IReadOnlyList<Guid>? EtiquetasIds);

public sealed record AtualizarTarefaRequest(
    string Titulo,
    string? Descricao,
    DateTimeOffset? DataDeInicio,
    DateTimeOffset? DataDePrazo,
    bool PrazoTemHorario,
    PrioridadeTarefa Prioridade,
    SituacaoTarefa Situacao,
    Guid? QuadroId,
    Guid? ColunaId,
    int Posicao,
    IReadOnlyList<Guid>? EtiquetasIds,
    int? VersaoEsperada);

public sealed record MoverTarefaQuadroRequest(
    Guid QuadroId,
    Guid ColunaId,
    int NovaPosicao,
    int? VersaoEsperada);

public sealed record TarefaResponse(
    Guid Id,
    Guid EspacoDeTrabalhoId,
    string Titulo,
    string? Descricao,
    DateTimeOffset? DataDeInicio,
    DateTimeOffset? DataDePrazo,
    bool PrazoTemHorario,
    PrioridadeTarefa Prioridade,
    SituacaoTarefa Situacao,
    DateTimeOffset? DataDeConclusao,
    Guid? QuadroId,
    Guid? ColunaId,
    int Posicao,
    IReadOnlyList<Guid> EtiquetasIds,
    DateTimeOffset DataDeCriacao,
    DateTimeOffset DataDeAtualizacao,
    int Versao,
    long SequenciaDeAlteracao,
    bool Excluida,
    DateTimeOffset? DataDeExclusao);
