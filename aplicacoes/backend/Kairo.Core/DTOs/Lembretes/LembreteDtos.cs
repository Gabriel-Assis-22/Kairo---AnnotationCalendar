using Kairo.Core.Comum.Paginacao;
using Kairo.Core.Enumeradores;

namespace Kairo.Core.DTOs.Lembretes;

public sealed class FiltroDeLembretesRequest : FiltroPaginado
{
    public Guid? EspacoDeTrabalhoId { get; set; }
    public TipoAlvoLembrete? TipoAlvo { get; set; }
    public Guid? AlvoId { get; set; }
    public bool? ApenasAtivos { get; set; }
}

public sealed record CriarLembreteRequest(
    Guid? Id,
    Guid EspacoDeTrabalhoId,
    TipoAlvoLembrete TipoAlvo,
    Guid? AlvoId,
    string Titulo,
    DateTimeOffset DataHoraDisparo,
    CanalLembrete Canal);

public sealed record AtualizarLembreteRequest(
    string Titulo,
    DateTimeOffset DataHoraDisparo,
    CanalLembrete Canal,
    bool Ativo,
    int? VersaoEsperada);

public sealed record LembreteResponse(
    Guid Id,
    Guid EspacoDeTrabalhoId,
    TipoAlvoLembrete TipoAlvo,
    Guid? AlvoId,
    string Titulo,
    DateTimeOffset DataHoraDisparo,
    CanalLembrete Canal,
    bool Ativo,
    bool Disparado,
    DateTimeOffset? DataDeDisparo,
    DateTimeOffset DataDeCriacao,
    DateTimeOffset DataDeAtualizacao,
    int Versao,
    long SequenciaDeAlteracao,
    bool Excluido,
    DateTimeOffset? DataDeExclusao);
