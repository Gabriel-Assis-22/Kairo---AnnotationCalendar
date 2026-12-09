using Kairo.Core.Comum.Paginacao;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Compromissos;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Kairo.Core.Repositorios.EfCore;

public sealed class RepositorioDeCompromissosEfCore : IRepositorioDeCompromissos
{
    private readonly KairoDbContext _contexto;

    public RepositorioDeCompromissosEfCore(KairoDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<ResultadoPaginado<Compromisso>> ObterPaginadosAsync(
        Guid usuarioId,
        FiltroDeCompromissosRequest filtro,
        CancellationToken cancellationToken)
    {
        var consulta = _contexto.Compromissos
            .AsNoTracking()
            .Where(c => c.UsuarioId == usuarioId && !c.Excluido);

        if (filtro.EspacoDeTrabalhoId.HasValue)
            consulta = consulta.Where(c => c.EspacoDeTrabalhoId == filtro.EspacoDeTrabalhoId.Value);

        if (filtro.Inicio.HasValue)
            consulta = consulta.Where(c => c.DataDeFim >= filtro.Inicio.Value.ToUniversalTime());

        if (filtro.Fim.HasValue)
            consulta = consulta.Where(c => c.DataDeInicio <= filtro.Fim.Value.ToUniversalTime());

        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var termo = $"%{filtro.Busca.Trim()}%";
            consulta = consulta.Where(c =>
                EF.Functions.ILike(c.Titulo, termo) ||
                (c.Local != null && EF.Functions.ILike(c.Local, termo)));
        }

        var total = await consulta.CountAsync(cancellationToken);
        var itens = await consulta
            .OrderBy(c => c.DataDeInicio)
            .Skip(filtro.Pular)
            .Take(filtro.TamanhoPagina)
            .ToListAsync(cancellationToken);

        return new ResultadoPaginado<Compromisso>(itens, filtro.Pagina, filtro.TamanhoPagina, total);
    }

    public async Task<Compromisso?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken)
    {
        var consulta = rastrear ? _contexto.Compromissos : _contexto.Compromissos.AsNoTracking();
        return await consulta.FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Id == id && !c.Excluido, cancellationToken);
    }

    public async Task AdicionarAsync(Compromisso compromisso, CancellationToken cancellationToken)
    {
        await _contexto.Compromissos.AddAsync(compromisso, cancellationToken);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
