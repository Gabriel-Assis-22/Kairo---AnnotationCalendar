namespace Kairo.Core.DTOs.EspacosDeTrabalho;

public sealed record CriarEspacoDeTrabalhoRequest(
    Guid? Id,
    string Nome,
    string? Descricao,
    string? Cor,
    string? Icone);

public sealed record AtualizarEspacoDeTrabalhoRequest(
    string Nome,
    string? Descricao,
    string? Cor,
    string? Icone,
    int? VersaoEsperada);

public sealed record EspacoDeTrabalhoResponse(
    Guid Id,
    string Nome,
    string? Descricao,
    string Cor,
    string Icone,
    bool EhPadrao,
    DateTimeOffset DataDeCriacao,
    DateTimeOffset DataDeAtualizacao,
    int Versao,
    long SequenciaDeAlteracao,
    bool Excluido,
    DateTimeOffset? DataDeExclusao);
