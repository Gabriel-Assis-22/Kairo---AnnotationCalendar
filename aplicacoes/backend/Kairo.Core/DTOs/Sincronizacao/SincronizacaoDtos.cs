using System.Text.Json;
using Kairo.Core.DTOs.Anexos;
using Kairo.Core.DTOs.Anotacoes;
using Kairo.Core.DTOs.Compromissos;
using Kairo.Core.DTOs.EspacosDeTrabalho;
using Kairo.Core.DTOs.Etiquetas;
using Kairo.Core.DTOs.Lembretes;
using Kairo.Core.DTOs.Preferencias;
using Kairo.Core.DTOs.Quadros;
using Kairo.Core.DTOs.Tarefas;
using Kairo.Core.Enumeradores;

namespace Kairo.Core.DTOs.Sincronizacao;

public sealed record OperacaoPushRequest(
    Guid IdOperacao,
    string DispositivoId,
    TipoEntidadeSincronizacao TipoEntidade,
    Guid EntidadeId,
    TipoOperacaoSincronizacao TipoOperacao,
    int VersaoEsperada,
    DateTimeOffset DataLocal,
    IReadOnlyList<string>? CamposAlterados,
    JsonElement? Payload);

public sealed record PushSincronizacaoRequest(
    string DispositivoId,
    IReadOnlyList<OperacaoPushRequest> Operacoes);

public sealed record ResultadoOperacaoPushResponse(
    Guid IdOperacao,
    TipoEntidadeSincronizacao TipoEntidade,
    Guid EntidadeId,
    EstadoSincronizacaoOperacao Estado,
    int? NovaVersao,
    long? SequenciaDeAlteracao,
    Guid? EntidadeConflitoId,
    string? Mensagem);

public sealed record PushSincronizacaoResponse(
    DateTimeOffset ProcessadoEm,
    long CursorAtual,
    IReadOnlyList<ResultadoOperacaoPushResponse> Resultados);

public sealed record PullSincronizacaoResponse(
    long CursorAnterior,
    long NovoCursor,
    bool TemMais,
    DateTimeOffset ServidorEm,
    IReadOnlyList<EspacoDeTrabalhoResponse> EspacosDeTrabalho,
    IReadOnlyList<QuadroResponse> Quadros,
    IReadOnlyList<ColunaResponse> Colunas,
    IReadOnlyList<EtiquetaResponse> Etiquetas,
    IReadOnlyList<TarefaResponse> Tarefas,
    IReadOnlyList<CompromissoResponse> Compromissos,
    IReadOnlyList<AnotacaoResponse> Anotacoes,
    IReadOnlyList<LembreteResponse> Lembretes,
    IReadOnlyList<AnexoResponse> Anexos,
    PreferenciaVisualResponse? PreferenciaVisual);
