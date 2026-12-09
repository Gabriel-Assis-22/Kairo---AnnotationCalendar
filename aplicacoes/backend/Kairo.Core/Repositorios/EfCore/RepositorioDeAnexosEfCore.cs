using Kairo.Core.Dados;
using Kairo.Core.Entidades;
using Kairo.Core.Enumeradores;
using Kairo.Core.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Kairo.Core.Repositorios.EfCore;

public sealed class RepositorioDeAnexosEfCore : IRepositorioDeAnexos
{
    private readonly KairoDbContext _contexto;

    public RepositorioDeAnexosEfCore(KairoDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<IReadOnlyList<Anexo>> ObterPorAlvoAsync(
        Guid usuarioId,
        TipoAlvoAnexo tipoAlvo,
        Guid alvoId,
        CancellationToken cancellationToken)
    {
        return await _contexto.Anexos
            .AsNoTracking()
            .Where(a => a.UsuarioId == usuarioId && a.TipoAlvo == tipoAlvo && a.AlvoId == alvoId && !a.Excluido)
            .OrderByDescending(a => a.DataDeCriacao)
            .ToListAsync(cancellationToken);
    }

    public async Task<Anexo?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken)
    {
        var consulta = rastrear ? _contexto.Anexos : _contexto.Anexos.AsNoTracking();
        return await consulta.FirstOrDefaultAsync(a => a.UsuarioId == usuarioId && a.Id == id && !a.Excluido, cancellationToken);
    }

    public async Task AdicionarAsync(Anexo anexo, CancellationToken cancellationToken)
    {
        await _contexto.Anexos.AddAsync(anexo, cancellationToken);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
