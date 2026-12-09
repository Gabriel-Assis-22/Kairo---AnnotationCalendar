namespace Kairo.Core.Comum.Constantes;

public static class KairoConstantes
{
    public const int PaginaPadrao = 1;
    public const int TamanhoPaginaPadrao = 20;
    public const int TamanhoPaginaMaximo = 100;

    public const int LimiteOperacoesPush = 50;
    public const int LimiteItensPull = 100;

    public const long TamanhoMaximoAnexoBytes = 5 * 1024 * 1024; // 5 MB

    public const string PaletaPadrao = "oceano";

    public static readonly IReadOnlySet<string> PaletasPermitidas =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "oceano",
            "esmeralda",
            "ambar",
            "ametista"
        };

    public static readonly IReadOnlySet<string> TiposConteudoAnexoPermitidos =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "application/pdf",
            "image/png",
            "image/jpeg",
            "image/webp",
            "text/plain",
            "text/markdown",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        };

    public static readonly IReadOnlySet<string> ExtensoesAnexoPermitidas =
        new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".pdf",
            ".png",
            ".jpg",
            ".jpeg",
            ".webp",
            ".txt",
            ".md",
            ".docx",
            ".xlsx"
        };
}
