using Kairo.Core.Comum.Constantes;

namespace Kairo.Core.Comum.Paginacao;

public class FiltroPaginado
{
    private int _pagina = KairoConstantes.PaginaPadrao;
    private int _tamanhoPagina = KairoConstantes.TamanhoPaginaPadrao;

    public int Pagina
    {
        get => _pagina;
        set => _pagina = value < 1 ? KairoConstantes.PaginaPadrao : value;
    }

    public int TamanhoPagina
    {
        get => _tamanhoPagina;
        set => _tamanhoPagina = value switch
        {
            < 1 => KairoConstantes.TamanhoPaginaPadrao,
            > KairoConstantes.TamanhoPaginaMaximo => KairoConstantes.TamanhoPaginaMaximo,
            _ => value
        };
    }

    public int Pular => (Pagina - 1) * TamanhoPagina;
}

public sealed class ResultadoPaginado<T>
{
    public IReadOnlyList<T> Itens { get; }
    public int Pagina { get; }
    public int TamanhoPagina { get; }
    public int TotalDeItens { get; }
    public int TotalDePaginas { get; }

    public ResultadoPaginado(IReadOnlyList<T> itens, int pagina, int tamanhoPagina, int totalDeItens)
    {
        Itens = itens;
        Pagina = pagina;
        TamanhoPagina = tamanhoPagina;
        TotalDeItens = totalDeItens;
        TotalDePaginas = totalDeItens == 0
            ? 0
            : (int)Math.Ceiling(totalDeItens / (double)tamanhoPagina);
    }
}
