using FluentValidation;
using Kairo.Core.Comum.Constantes;
using Kairo.Core.Dados;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Repositorios.EfCore;
using Kairo.Core.Servicos;
using Kairo.Core.Sincronizacao;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kairo.Core;

public static class DependencyInjection
{
    public static IServiceCollection AdicionarKairoCore(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<OpcoesJwt>(configuration.GetSection(OpcoesJwt.Secao));
        services.Configure<OpcoesArmazenamento>(configuration.GetSection(OpcoesArmazenamento.Secao));
        services.AddSingleton(TimeProvider.System);

        var connectionStringBruta = configuration.GetConnectionString("Padrao")
            ?? throw new InvalidOperationException("ConnectionStrings:Padrao nao configurada.");
        var connectionString = NormalizadorConnectionString.Normalizar(connectionStringBruta);

        services.AddDbContext<KairoDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsAssembly(typeof(KairoDbContext).Assembly.FullName);
                npgsql.MigrationsHistoryTable("__ef_migrations_history");
                npgsql.CommandTimeout(30);
                npgsql.EnableRetryOnFailure(maxRetryCount: 3, maxRetryDelay: TimeSpan.FromSeconds(5), errorCodesToAdd: null);
            });
        });

        services.AddIdentityCore<Usuario>(options =>
        {
            options.User.RequireUniqueEmail = true;
            options.SignIn.RequireConfirmedEmail = false;
            options.Password.RequiredLength = 8;
            options.Password.RequireDigit = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireUppercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Lockout.AllowedForNewUsers = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
        })
        .AddEntityFrameworkStores<KairoDbContext>()
        .AddDefaultTokenProviders();

        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        // Repositorios EF Core
        services.AddScoped<IRepositorioDeEspacosDeTrabalho, RepositorioDeEspacosDeTrabalhoEfCore>();
        services.AddScoped<IRepositorioDeTarefas, RepositorioDeTarefasEfCore>();
        services.AddScoped<IRepositorioDeEtiquetas, RepositorioDeEtiquetasEfCore>();
        services.AddScoped<IRepositorioDeQuadros, RepositorioDeQuadrosEfCore>();
        services.AddScoped<IRepositorioDeCompromissos, RepositorioDeCompromissosEfCore>();
        services.AddScoped<IRepositorioDeAnotacoes, RepositorioDeAnotacoesEfCore>();
        services.AddScoped<IRepositorioDeLembretes, RepositorioDeLembretesEfCore>();
        services.AddScoped<IRepositorioDeAnexos, RepositorioDeAnexosEfCore>();
        services.AddScoped<IRepositorioDePreferenciasVisuais, RepositorioDePreferenciasVisuaisEfCore>();

        // Servicos
        services.AddScoped<IServicoDeEmail, ServicoDeEmailDesenvolvimento>();
        services.AddSingleton<IArmazenamentoDeArquivos, ArmazenamentoDeArquivosLocal>();
        services.AddScoped<IServicoDeAutenticacao, ServicoDeAutenticacao>();
        services.AddScoped<IServicoDeEspacosDeTrabalho, ServicoDeEspacosDeTrabalho>();
        services.AddScoped<IServicoDeTarefas, ServicoDeTarefas>();
        services.AddScoped<IServicoDeEtiquetas, ServicoDeEtiquetas>();
        services.AddScoped<IServicoDeQuadros, ServicoDeQuadros>();
        services.AddScoped<IServicoDeCompromissos, ServicoDeCompromissos>();
        services.AddScoped<IServicoDeAnotacoes, ServicoDeAnotacoes>();
        services.AddScoped<IServicoDeLembretes, ServicoDeLembretes>();
        services.AddScoped<IServicoDeAnexos, ServicoDeAnexos>();
        services.AddScoped<IServicoDePreferenciasVisuais, ServicoDePreferenciasVisuais>();
        services.AddScoped<IServicoDeSincronizacao, ServicoDeSincronizacao>();

        return services;
    }
}
