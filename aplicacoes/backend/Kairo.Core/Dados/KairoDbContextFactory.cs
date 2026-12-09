using Kairo.Core.Comum.Constantes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Kairo.Core.Dados;

public sealed class KairoDbContextFactory : IDesignTimeDbContextFactory<KairoDbContext>
{
    public KairoDbContext CreateDbContext(string[] args)
    {
        CarregadorDeEnv.CarregarSeExistir();

        var connectionStringBruta = Environment.GetEnvironmentVariable("ConnectionStrings__Padrao")
            ?? "Host=localhost;Port=5432;Database=kairo_design;Username=kairo;Password=design_only";
        var connectionString = NormalizadorConnectionString.Normalizar(connectionStringBruta);

        var optionsBuilder = new DbContextOptionsBuilder<KairoDbContext>();
        optionsBuilder.UseNpgsql(connectionString, npgsql =>
        {
            npgsql.MigrationsAssembly(typeof(KairoDbContext).Assembly.FullName);
            npgsql.MigrationsHistoryTable("__ef_migrations_history");
        });

        return new KairoDbContext(optionsBuilder.Options);
    }
}
