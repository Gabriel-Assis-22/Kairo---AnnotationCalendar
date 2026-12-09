using Npgsql;

namespace Kairo.Core.Comum.Constantes;

public static class NormalizadorConnectionString
{
    public static string Normalizar(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("ConnectionStrings:Padrao nao configurada.");

        var valor = connectionString.Trim();
        if (!valor.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
            !valor.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return valor;
        }

        // Converte automaticamente URLs no formato da Render (postgresql://user:pass@host/db) para Npgsql.
        var uri = new Uri(valor);
        var credenciais = uri.UserInfo.Split(':', 2);
        var usuario = credenciais.Length > 0 ? Uri.UnescapeDataString(credenciais[0]) : string.Empty;
        var senha = credenciais.Length > 1 ? Uri.UnescapeDataString(credenciais[1]) : string.Empty;

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort || uri.Port <= 0 ? 5432 : uri.Port,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = usuario,
            Password = senha,
            SslMode = SslMode.Require
        };

        return builder.ConnectionString;
    }
}
