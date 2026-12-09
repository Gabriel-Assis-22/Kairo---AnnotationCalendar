using Kairo.Core.Enumeradores;

namespace Kairo.Core.DTOs.Preferencias;

public sealed record AtualizarPreferenciaVisualRequest(
    TemaVisual Tema,
    EstiloDeSuperficie EstiloDeSuperficie,
    string PaletaId,
    bool EfeitosReduzidos,
    int? VersaoEsperada);

public sealed record PreferenciaVisualResponse(
    Guid Id,
    TemaVisual Tema,
    EstiloDeSuperficie EstiloDeSuperficie,
    string PaletaId,
    bool EfeitosReduzidos,
    DateTimeOffset DataDeAtualizacao,
    int Versao,
    long SequenciaDeAlteracao);
