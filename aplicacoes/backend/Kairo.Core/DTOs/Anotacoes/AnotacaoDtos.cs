using Kairo.Core.Comum.Paginacao;

namespace Kairo.Core.DTOs.Anotacoes;

public sealed class FiltroDeAnotacoesRequest : FiltroPaginado
{
    public Guid? EspacoDeTrabalhoId { get; set; }
    public string? Busca { get; set; }
}

public sealed record CriarAnotacaoRequest(
    Guid? Id,
    Guid EspacoDeTrabalhoId,
    string Titulo,
    string? Conteudo);

public sealed record AtualizarAnotacaoRequest(
    string Titulo,
    string? Conteudo,
    int? VersaoEsperada);

public sealed record AnotacaoResponse(
    Guid Id,
    Guid EspacoDeTrabalhoId,
    string Titulo,
    string Conteudo,
    bool EhCopiaDeConflito,
    Guid? AnotacaoOrigemId,
    DateTimeOffset DataDeCriacao,
    DateTimeOffset DataDeAtualizacao,
    int Versao,
    long SequenciaDeAlteracao,
    bool Excluida,
    DateTimeOffset? DataDeExclusao);
