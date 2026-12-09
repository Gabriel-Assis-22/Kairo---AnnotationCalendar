using Kairo.Core.Comum.Paginacao;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Anotacoes;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Kairo.Core.Repositorios.EfCore;

public sealed class RepositorioDeAnotacoesEfCore : IRepositorioDeAnotacoes
{
    private readonly KairoDbContext _contexto;

    public RepositorioDeAnotacoesEfCore(KairoDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<ResultadoPaginado<Anotacao>> ObterPaginadasAsync(
        Guid usuarioId,
        FiltroDeAnotacoesRequest filtro,
        CancellationToken cancellationToken)
    {
        var consulta = _contexto.Anotacoes
            .AsNoTracking()
            .Where(a => a.UsuarioId == usuarioId && !a.Excluida);

        if (filtro.EspacoDeTrabalhoId.HasValue)
            consulta = consulta.Where(a => a.EspacoDeTrabalhoId == filtro.EspacoDeTrabalhoId.Value);

        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var termo = $"%{filtro.Busca.Trim()}%";
            consulta = consulta.Where(a =>
                EF.Functions.ILike(a.Titulo, termo) ||
                EF.Functions.ILike(a.Conteudo, termo));
        }

        var total = await consulta.CountAsync(cancellationToken);
        var itens = await consulta
            .OrderByDescending(a => a.DataDeAtualizacao)
            .Skip(filtro.Pular)
            .Take(filtro.TamanhoPagina)
            .ToListAsync(cancellationToken);

        return new ResultadoPaginado<Anotacao>(itens, filtro.Pagina, filtro.TamanhoPagina, total);
    }

    public async Task<Anotacao?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken)
    {
        var consulta = rastrear ? _contexto.Anotacoes : _contexto.Anotacoes.AsNoTracking();
        return await consulta.FirstOrDefaultAsync(a => a.UsuarioId == usuarioId && a.Id == id && !a.Excluida, cancellationToken);
    }

    public async Task AdicionarAsync(Anotacao anotacao, CancellationToken cancellationToken)
    {
        await _contexto.Anotacoes.AddAsync(anotacao, cancellationToken);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
