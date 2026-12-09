using Kairo.Core.Dados;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Kairo.Core.Repositorios.EfCore;

public sealed class RepositorioDePreferenciasVisuaisEfCore : IRepositorioDePreferenciasVisuais
{
    private readonly KairoDbContext _contexto;

    public RepositorioDePreferenciasVisuaisEfCore(KairoDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<PreferenciaVisual?> ObterPorUsuarioAsync(Guid usuarioId, bool rastrear, CancellationToken cancellationToken)
    {
        var consulta = rastrear ? _contexto.PreferenciasVisuais : _contexto.PreferenciasVisuais.AsNoTracking();
        return await consulta.FirstOrDefaultAsync(p => p.UsuarioId == usuarioId, cancellationToken);
    }

    public async Task AdicionarAsync(PreferenciaVisual preferencia, CancellationToken cancellationToken)
    {
        await _contexto.PreferenciasVisuais.AddAsync(preferencia, cancellationToken);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
