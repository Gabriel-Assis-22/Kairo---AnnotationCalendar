using Kairo.Core.Comum.Paginacao;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Tarefas;
using Kairo.Core.Entidades;
using Kairo.Core.Interfaces.Repositorios;
using Microsoft.EntityFrameworkCore;

namespace Kairo.Core.Repositorios.EfCore;

public sealed class RepositorioDeTarefasEfCore : IRepositorioDeTarefas
{
    private readonly KairoDbContext _contexto;

    public RepositorioDeTarefasEfCore(KairoDbContext contexto)
    {
        _contexto = contexto;
    }

    public async Task<ResultadoPaginado<Tarefa>> ObterPaginadasAsync(
        Guid usuarioId,
        FiltroDeTarefasRequest filtro,
        CancellationToken cancellationToken)
    {
        var consulta = _contexto.Tarefas
            .AsNoTracking()
            .Include(t => t.TarefaEtiquetas)
            .Where(t => t.UsuarioId == usuarioId && !t.Excluida);

        if (filtro.EspacoDeTrabalhoId.HasValue)
            consulta = consulta.Where(t => t.EspacoDeTrabalhoId == filtro.EspacoDeTrabalhoId.Value);

        if (filtro.Situacao.HasValue)
            consulta = consulta.Where(t => t.Situacao == filtro.Situacao.Value);

        if (filtro.Prioridade.HasValue)
            consulta = consulta.Where(t => t.Prioridade == filtro.Prioridade.Value);

        if (filtro.QuadroId.HasValue)
            consulta = consulta.Where(t => t.QuadroId == filtro.QuadroId.Value);

        if (filtro.EtiquetaId.HasValue)
            consulta = consulta.Where(t => t.TarefaEtiquetas.Any(te => te.EtiquetaId == filtro.EtiquetaId.Value));

        if (filtro.PrazoAte.HasValue)
            consulta = consulta.Where(t => t.DataDePrazo != null && t.DataDePrazo <= filtro.PrazoAte.Value.ToUniversalTime());

        if (!string.IsNullOrWhiteSpace(filtro.Busca))
        {
            var termo = $"%{filtro.Busca.Trim()}%";
            consulta = consulta.Where(t =>
                EF.Functions.ILike(t.Titulo, termo) ||
                (t.Descricao != null && EF.Functions.ILike(t.Descricao, termo)));
        }

        var total = await consulta.CountAsync(cancellationToken);

        consulta = (filtro.OrdenarPor?.ToLowerInvariant(), filtro.OrdemDecrescente) switch
        {
            ("prioridade", false) => consulta.OrderBy(t => t.Prioridade).ThenBy(t => t.DataDePrazo),
            ("prioridade", true) => consulta.OrderByDescending(t => t.Prioridade).ThenBy(t => t.DataDePrazo),
            ("titulo", false) => consulta.OrderBy(t => t.Titulo),
            ("titulo", true) => consulta.OrderByDescending(t => t.Titulo),
            ("atualizacao", false) => consulta.OrderBy(t => t.DataDeAtualizacao),
            ("atualizacao", true) => consulta.OrderByDescending(t => t.DataDeAtualizacao),
            ("prazo", true) => consulta.OrderByDescending(t => t.DataDePrazo == null).ThenByDescending(t => t.DataDePrazo),
            _ => consulta.OrderBy(t => t.DataDePrazo == null).ThenBy(t => t.DataDePrazo).ThenByDescending(t => t.Prioridade)
        };

        var itens = await consulta
            .Skip(filtro.Pular)
            .Take(filtro.TamanhoPagina)
            .ToListAsync(cancellationToken);

        return new ResultadoPaginado<Tarefa>(itens, filtro.Pagina, filtro.TamanhoPagina, total);
    }

    public async Task<Tarefa?> ObterPorIdAsync(Guid usuarioId, Guid id, bool rastrear, CancellationToken cancellationToken)
    {
        var consulta = rastrear
            ? _contexto.Tarefas.Include(t => t.TarefaEtiquetas)
            : _contexto.Tarefas.AsNoTracking().Include(t => t.TarefaEtiquetas);

        return await consulta.FirstOrDefaultAsync(t => t.UsuarioId == usuarioId && t.Id == id && !t.Excluida, cancellationToken);
    }

    public async Task AdicionarAsync(Tarefa tarefa, CancellationToken cancellationToken)
    {
        await _contexto.Tarefas.AddAsync(tarefa, cancellationToken);
    }

    public async Task SalvarAlteracoesAsync(CancellationToken cancellationToken)
    {
        await _contexto.SaveChangesAsync(cancellationToken);
    }
}
