using Kairo.Core.Enumeradores;

namespace Kairo.Core.DTOs.Anexos;

public sealed record CriarAnexoMetadadosRequest(
    Guid? Id,
    Guid EspacoDeTrabalhoId,
    TipoAlvoAnexo TipoAlvo,
    Guid AlvoId,
    string NomeOriginal,
    string TipoConteudo,
    long TamanhoEmBytes);

public sealed record AnexoResponse(
    Guid Id,
    Guid EspacoDeTrabalhoId,
    TipoAlvoAnexo TipoAlvo,
    Guid AlvoId,
    string NomeOriginal,
    string TipoConteudo,
    long TamanhoEmBytes,
    string HashSha256,
    DateTimeOffset DataDeCriacao,
    DateTimeOffset DataDeAtualizacao,
    int Versao,
    long SequenciaDeAlteracao,
    bool Excluido,
    DateTimeOffset? DataDeExclusao);

public sealed record DownloadAnexoResultado(
    Stream Conteudo,
    string NomeOriginal,
    string TipoConteudo);
