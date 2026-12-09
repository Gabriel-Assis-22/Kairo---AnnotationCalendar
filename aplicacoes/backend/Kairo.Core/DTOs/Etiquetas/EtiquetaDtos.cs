namespace Kairo.Core.DTOs.Etiquetas;

public sealed record CriarEtiquetaRequest(
    Guid? Id,
    Guid EspacoDeTrabalhoId,
    string Nome,
    string? Cor);

public sealed record AtualizarEtiquetaRequest(
    string Nome,
    string? Cor,
    int? VersaoEsperada);

public sealed record EtiquetaResponse(
    Guid Id,
    Guid EspacoDeTrabalhoId,
    string Nome,
    string Cor,
    DateTimeOffset DataDeCriacao,
    DateTimeOffset DataDeAtualizacao,
    int Versao,
    long SequenciaDeAlteracao,
    bool Excluida,
    DateTimeOffset? DataDeExclusao);
