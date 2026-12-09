using Kairo.Core.Entidades;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Kairo.Core.Dados;

public sealed class KairoDbContext : IdentityDbContext<Usuario, IdentityRole<Guid>, Guid>
{
    public const string NomeSequenciaSincronizacao = "kairo_sequencia_alteracao";

    public DbSet<TokenDeAtualizacao> TokensDeAtualizacao => Set<TokenDeAtualizacao>();
    public DbSet<EspacoDeTrabalho> EspacosDeTrabalho => Set<EspacoDeTrabalho>();
    public DbSet<Quadro> Quadros => Set<Quadro>();
    public DbSet<Coluna> Colunas => Set<Coluna>();
    public DbSet<Etiqueta> Etiquetas => Set<Etiqueta>();
    public DbSet<Tarefa> Tarefas => Set<Tarefa>();
    public DbSet<TarefaEtiqueta> TarefaEtiquetas => Set<TarefaEtiqueta>();
    public DbSet<Compromisso> Compromissos => Set<Compromisso>();
    public DbSet<Anotacao> Anotacoes => Set<Anotacao>();
    public DbSet<Lembrete> Lembretes => Set<Lembrete>();
    public DbSet<Anexo> Anexos => Set<Anexo>();
    public DbSet<PreferenciaVisual> PreferenciasVisuais => Set<PreferenciaVisual>();
    public DbSet<OperacaoSincronizacaoProcessada> OperacoesSincronizacaoProcessadas => Set<OperacaoSincronizacaoProcessada>();

    public KairoDbContext(DbContextOptions<KairoDbContext> options) : base(options)
    {
    }

    public async Task<long> ObterProximaSequenciaAsync(CancellationToken cancellationToken)
    {
        var resultados = await Database
            .SqlQueryRaw<long>("SELECT nextval('kairo_sequencia_alteracao') AS \"Value\"")
            .ToListAsync(cancellationToken);

        return resultados[0];
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.HasSequence<long>(NomeSequenciaSincronizacao)
            .StartsAt(1)
            .IncrementsBy(1);

        builder.ApplyConfigurationsFromAssembly(typeof(KairoDbContext).Assembly);
    }
}
