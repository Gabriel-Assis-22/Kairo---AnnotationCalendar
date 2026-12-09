using Kairo.Core.Comum.Paginacao;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Lembretes;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Kairo.Core.Repositorios.EfCore;

public sealed class RepositorioDeLembretesEfCore : IRepositorioDeLembretes
{
    private readonly KairoDbContext _contexto;

    public RepositorioDeLembretesEfCore(KairoDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<ResultadoPaginado<Lembrete>> ObterPaginadosAsync(
        Guid usuarioId,
        FiltroDeLembretesRequest filtro,
        CancellationToken cancellationToken)
    {
        var consulta = _contexto.Lembretes
            .AsNoTracking()
            .Where(l => l.UsuarioId == usuarioId && !l.Excluido);

        if (filtro.EspacoDeTrabalhoId.HasValue)
            consulta = consulta.Where(l => l.EspacoDeTrabalhoId == filtro.EspacoDeTrabalhoId.Value);

        if (filtro.TipoAlvo.HasValue)
            consulta = consulta.Where(l => l.TipoAlvo == filtro.TipoAlvo.Value);

        if (filtro.AlvoId.HasValue)
            consulta = consulta.Where(l => l.AlvoId == filtro.AlvoId.Value);

        if (filtro.ApenasAtivos == true)
            consulta = consulta.Where(l => l.Ativo && !l.Disparado);

        var total = await consulta.CountAsync(cancellationToken);
        var itens = await consulta
            .OrderBy(l => l.DataHoraDisparo)
            .Skip(filtro.Pular)
            .Take(filtro.TamanhoPagina)
            .ToListAsync(cancellationToken);

        return new ResultadoPaginado<Lembrete>(itens, filtro.Pagina, filtro.TamanhoPagina, total);
    }

    public async Task<Lembrete?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken)
    {
        var consulta = rastrear ? _contexto.Lembretes : _contexto.Lembretes.AsNoTracking();
        return await consulta.FirstOrDefaultAsync(l => l.UsuarioId == usuarioId && l.Id == id && !l.Excluido, cancellationToken);
    }

    public async Task AdicionarAsync(Lembrete lembrete, CancellationToken cancellationToken)
    {
        await _contexto.Lembretes.AddAsync(lembrete, cancellationToken);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
