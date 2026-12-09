using Kairo.Core.Comum.Paginacao;

namespace Kairo.Core.DTOs.Compromissos;

public sealed class FiltroDeCompromissosRequest : FiltroPaginado
{
    public Guid? EspacoDeTrabalhoId { get; set; }
    public DateTimeOffset? Inicio { get; set; }
    public DateTimeOffset? Fim { get; set; }
    public string? Busca { get; set; }
}

public sealed record CriarCompromissoRequest(
    Guid? Id,
    Guid EspacoDeTrabalhoId,
    string Titulo,
    string? Descricao,
    DateTimeOffset DataDeInicio,
    DateTimeOffset DataDeFim,
    bool DiaInteiro,
    string? Local);

public sealed record AtualizarCompromissoRequest(
    string Titulo,
    string? Descricao,
    DateTimeOffset DataDeInicio,
    DateTimeOffset DataDeFim,
    bool DiaInteiro,
    string? Local,
    int? VersaoEsperada);

public sealed record CompromissoResponse(
    Guid Id,
    Guid EspacoDeTrabalhoId,
    string Titulo,
    string? Descricao,
    DateTimeOffset DataDeInicio,
    DateTimeOffset DataDeFim,
    bool DiaInteiro,
    string? Local,
    DateTimeOffset DataDeCriacao,
    DateTimeOffset DataDeAtualizacao,
    int Versao,
    long SequenciaDeAlteracao,
    bool Excluido,
    DateTimeOffset? DataDeExclusao);
