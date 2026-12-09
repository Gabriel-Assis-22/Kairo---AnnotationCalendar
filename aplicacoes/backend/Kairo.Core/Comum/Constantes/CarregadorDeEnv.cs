namespace Kairo.Core.Comum.Constantes;

public static class CarregadorDeEnv
{
    public static void CarregarSeExistir()
    {
        var caminhoEnv = LocalizarArquivoEnv(Directory.GetCurrentDirectory())
            ?? LocalizarArquivoEnv(AppContext.BaseDirectory);

        if (caminhoEnv is null)
            return;

        foreach (var linhaBruta in File.ReadAllLines(caminhoEnv))
        {
            var linha = linhaBruta.Trim();
            if (string.IsNullOrEmpty(linha) || linha.StartsWith('#'))
                continue;

            var indiceIgual = linha.IndexOf('=');
            if (indiceIgual <= 0)
                continue;

            var chave = linha[..indiceIgual].Trim();
            var valor = linha[(indiceIgual + 1)..].Trim();

            if (valor.Length >= 2 &&
                ((valor.StartsWith('"') && valor.EndsWith('"')) ||
                 (valor.StartsWith('\'') && valor.EndsWith('\''))))
            {
                valor = valor[1..^1];
            }

            // Variaveis ja definidas no sistema operacional (Docker/Render/CI) tem prioridade.
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(chave)))
            {
                Environment.SetEnvironmentVariable(chave, valor);
            }
        }
    }

    private static string? LocalizarArquivoEnv(string diretorioInicial)
    {
        var atual = new DirectoryInfo(diretorioInicial);
        for (var nivel = 0; nivel < 6 && atual is not null; nivel++)
        {
            var candidato = Path.Combine(atual.FullName, ".env");
            if (File.Exists(candidato))
                return candidato;

            atual = atual.Parent;
        }

        return null;
    }
}
