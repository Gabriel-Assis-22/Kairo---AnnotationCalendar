namespace Kairo.Core.DTOs.Quadros;

public sealed record CriarQuadroRequest(
    Guid? Id,
    Guid EspacoDeTrabalhoId,
    string Nome,
    string? Descricao);

public sealed record AtualizarQuadroRequest(
    string Nome,
    string? Descricao,
    int? VersaoEsperada);

public sealed record CriarColunaRequest(
    Guid? Id,
    string Nome,
    int Posicao,
    bool EhColunaDeConclusao);

public sealed record AtualizarColunaRequest(
    string Nome,
    int Posicao,
    bool EhColunaDeConclusao,
    int? VersaoEsperada);

public sealed record ColunaResponse(
    Guid Id,
    Guid QuadroId,
    string Nome,
    int Posicao,
    bool EhColunaDeConclusao,
    DateTimeOffset DataDeCriacao,
    DateTimeOffset DataDeAtualizacao,
    int Versao,
    long SequenciaDeAlteracao,
    bool Excluida,
    DateTimeOffset? DataDeExclusao);

public sealed record QuadroResponse(
    Guid Id,
    Guid EspacoDeTrabalhoId,
    string Nome,
    string? Descricao,
    bool EhPadrao,
    IReadOnlyList<ColunaResponse> Colunas,
    DateTimeOffset DataDeCriacao,
    DateTimeOffset DataDeAtualizacao,
    int Versao,
    long SequenciaDeAlteracao,
    bool Excluido,
    DateTimeOffset? DataDeExclusao);
