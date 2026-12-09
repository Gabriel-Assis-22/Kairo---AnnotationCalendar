using Kairo.Core.Dados;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Kairo.Core.Repositorios.EfCore;

public sealed class RepositorioDeEtiquetasEfCore : IRepositorioDeEtiquetas
{
    private readonly KairoDbContext _contexto;

    public RepositorioDeEtiquetasEfCore(KairoDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Etiqueta>> ObterTodasAsync(
        Guid usuarioId,
        Guid? espacoDeTrabalhoId,
        CancellationToken cancellationToken)
    {
        var consulta = _contexto.Etiquetas
            .AsNoTracking()
            .Where(e => e.UsuarioId == usuarioId && !e.Excluida);

        if (espacoDeTrabalhoId.HasValue)
            consulta = consulta.Where(e => e.EspacoDeTrabalhoId == espacoDeTrabalhoId.Value);

        return await consulta.OrderBy(e => e.Nome).ToListAsync(cancellationToken);
    }

    public async Task<Etiqueta?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        return await _contexto.Etiquetas
            .FirstOrDefaultAsync(e => e.UsuarioId == usuarioId && e.Id == id && !e.Excluida, cancellationToken);
    }

    public async Task<IReadOnlyList<Guid>> FiltrarIdsValidosAsync(
        Guid usuarioId,
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken)
    {
        var listaIds = ids.Distinct().ToList();
        if (listaIds.Count == 0)
            return [];

        return await _contexto.Etiquetas
            .AsNoTracking()
            .Where(e => e.UsuarioId == usuarioId && !e.Excluida && listaIds.Contains(e.Id))
            .Select(e => e.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task AdicionarAsync(Etiqueta etiqueta, CancellationToken cancellationToken)
    {
        await _contexto.Etiquetas.AddAsync(etiqueta, cancellationToken);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
