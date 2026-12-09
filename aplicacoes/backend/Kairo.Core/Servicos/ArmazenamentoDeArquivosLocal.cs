using System.Security.Cryptography;
using Kairo.Core.Comum.Constantes;
using Kairo.Core.Interfaces.Servicos;
using Microsoft.Extensions.Options;

namespace Kairo.Core.Servicos;

public sealed class ArmazenamentoDeArquivosLocal : IArmazenamentoDeArquivos
{
    private readonly string _diretorioBase;

    public ArmazenamentoDeArquivosLocal(IOptions<OpcoesArmazenamento> opcoes)
    {
        _diretorioBase = Path.GetFullPath(opcoes.Value.DiretorioAnexos);
    }

    public async Task<(string CaminhoRelativo, string HashSha256)> SalvarAsync(
        Guid usuarioId,
        Guid anexoId,
        string extensao,
        Stream conteudo,
        CancellationToken cancellationToken)
    {
        var extensaoSegura = Path.GetExtension(extensao).ToLowerInvariant();
        var subpastaUsuario = usuarioId.ToString("N");
        var nomeArquivoSeguro = $"{anexoId:N}{extensaoSegura}";
        var caminhoRelativo = Path.Combine(subpastaUsuario, nomeArquivoSeguro);
        var caminhoCompleto = ObterCaminhoSeguro(caminhoRelativo);

        Directory.CreateDirectory(Path.GetDirectoryName(caminhoCompleto)!);

        using var sha256 = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        await using var arquivoDestino = new FileStream(
            caminhoCompleto,
            FileMode.Create,
            FileAccess.Write,
            FileShare.None,
            81920,
            useAsync: true);

        var buffer = new byte[81920];
        int lidos;
        while ((lidos = await conteudo.ReadAsync(buffer, cancellationToken)) > 0)
        {
            sha256.AppendData(buffer, 0, lidos);
            await arquivoDestino.WriteAsync(buffer.AsMemory(0, lidos), cancellationToken);
        }

        var hashHex = Convert.ToHexString(sha256.GetHashAndReset()).ToLowerInvariant();
        return (caminhoRelativo.Replace('\\', '/'), hashHex);
    }

    public Task<Stream?> AbrirLeituraAsync(string caminhoRelativo, CancellationToken cancellationToken)
    {
        var caminhoCompleto = ObterCaminhoSeguro(caminhoRelativo);
        if (!File.Exists(caminhoCompleto))
            return Task.FromResult<Stream?>(null);

        Stream fluxo = new FileStream(
            caminhoCompleto,
            FileMode.Open,
            FileAccess.Read,
            FileShare.Read,
            81920,
            useAsync: true);

        return Task.FromResult<Stream?>(fluxo);
    }

    public Task RemoverSeExistirAsync(string caminhoRelativo, CancellationToken cancellationToken)
    {
        var caminhoCompleto = ObterCaminhoSeguro(caminhoRelativo);
        if (File.Exists(caminhoCompleto))
            File.Delete(caminhoCompleto);

        return Task.CompletedTask;
    }

    private string ObterCaminhoSeguro(string caminhoRelativo)
    {
        var caminhoCombinado = Path.GetFullPath(Path.Combine(_diretorioBase, caminhoRelativo));
        if (!caminhoCombinado.StartsWith(_diretorioBase, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Caminho de arquivo fora do diretorio autorizado.");

        return caminhoCombinado;
    }
}
