using Kairo.Core.Dados;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Kairo.Core.Repositorios.EfCore;

public sealed class RepositorioDeQuadrosEfCore : IRepositorioDeQuadros
{
    private readonly KairoDbContext _contexto;

    public RepositorioDeQuadrosEfCore(KairoDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Quadro>> ObterTodosAsync(
        Guid usuarioId,
        Guid? espacoDeTrabalhoId,
        CancellationToken cancellationToken)
    {
        var consulta = _contexto.Quadros
            .AsNoTracking()
            .Include(q => q.Colunas.Where(c => !c.Excluida).OrderBy(c => c.Posicao))
            .Where(q => q.UsuarioId == usuarioId && !q.Excluido);

        if (espacoDeTrabalhoId.HasValue)
            consulta = consulta.Where(q => q.EspacoDeTrabalhoId == espacoDeTrabalhoId.Value);

        return await consulta
            .OrderByDescending(q => q.EhPadrao)
            .ThenBy(q => q.Nome)
            .ToListAsync(cancellationToken);
    }

    public async Task<Quadro?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken)
    {
        var consulta = rastrear
            ? _contexto.Quadros.Include(q => q.Colunas)
            : _contexto.Quadros.AsNoTracking().Include(q => q.Colunas);

        return await consulta.FirstOrDefaultAsync(q => q.UsuarioId == usuarioId && q.Id == id && !q.Excluido, cancellationToken);
    }

    public async Task<Coluna?> ObterColunaPorIdAsync(
        Guid usuarioId,
        Guid quadroId,
        Guid colunaId,
        CancellationToken cancellationToken)
    {
        return await _contexto.Colunas
            .FirstOrDefaultAsync(
                c => c.UsuarioId == usuarioId && c.QuadroId == quadroId && c.Id == colunaId && !c.Excluida,
                cancellationToken);
    }

    public async Task AdicionarAsync(Quadro quadro, CancellationToken cancellationToken)
    {
        await _contexto.Quadros.AddAsync(quadro, cancellationToken);
    }

    public async Task AdicionarColunaAsync(Coluna coluna, CancellationToken cancellationToken)
    {
        await _contexto.Colunas.AddAsync(coluna, cancellationToken);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
