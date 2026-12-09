namespace Kairo.Core.Comum.Constantes;

public sealed class OpcoesJwt
{
    public const string Secao = "Jwt";

    public string ChaveSecreta { get; set; } = string.Empty;
    public string Emissor { get; set; } = "Kairo.Api";
    public string Audiencia { get; set; } = "Kairo.Clientes";
    public int ExpiracaoAccessTokenMinutos { get; set; } = 15;
    public int ExpiracaoRefreshTokenDias { get; set; } = 30;
}

public sealed class OpcoesArmazenamento
{
    public const string Secao = "Armazenamento";

    public string DiretorioAnexos { get; set; } = "armazenamento/anexos";
    public long TamanhoMaximoAnexoBytes { get; set; } = KairoConstantes.TamanhoMaximoAnexoBytes;
}
