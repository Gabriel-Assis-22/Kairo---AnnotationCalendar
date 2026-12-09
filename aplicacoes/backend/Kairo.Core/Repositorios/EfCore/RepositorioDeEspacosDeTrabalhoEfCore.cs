using Kairo.Core.Dados;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Kairo.Core.Repositorios.EfCore;

public sealed class RepositorioDeEspacosDeTrabalhoEfCore : IRepositorioDeEspacosDeTrabalho
{
    private readonly KairoDbContext _contexto;

    public RepositorioDeEspacosDeTrabalhoEfCore(KairoDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<EspacoDeTrabalho>> ObterTodosAsync(Guid usuarioId, CancellationToken cancellationToken)
    {
        return await _contexto.EspacosDeTrabalho
            .AsNoTracking()
            .Where(e => e.UsuarioId == usuarioId && !e.Excluido)
            .OrderByDescending(e => e.EhPadrao)
            .ThenBy(e => e.Nome)
            .ToListAsync(cancellationToken);
    }

    public async Task<EspacoDeTrabalho?> ObterPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        return await _contexto.EspacosDeTrabalho
            .FirstOrDefaultAsync(e => e.UsuarioId == usuarioId && e.Id == id && !e.Excluido, cancellationToken);
    }

    public async Task<bool> ExisteAtivoAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken)
    {
        return await _contexto.EspacosDeTrabalho
            .AsNoTracking()
            .AnyAsync(e => e.UsuarioId == usuarioId && e.Id == id && !e.Excluido, cancellationToken);
    }

    public async Task AdicionarAsync(EspacoDeTrabalho espaco, CancellationToken cancellationToken)
    {
        await _contexto.EspacosDeTrabalho.AddAsync(espaco, cancellationToken);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
