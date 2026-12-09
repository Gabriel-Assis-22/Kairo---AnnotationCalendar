namespace Kairo.Core.Comum.Excecoes;

public abstract class KairoExcecao : Exception
{
    protected KairoExcecao(string mensagem) : base(mensagem)
    {
    }
}

public sealed class ExcecaoDeDominio : KairoExcecao
{
    public ExcecaoDeDominio(string mensagem) : base(mensagem)
    {
    }
}

public sealed class ExcecaoNaoEncontrado : KairoExcecao
{
    public ExcecaoNaoEncontrado(string mensagem) : base(mensagem)
    {
    }
}

public sealed class ExcecaoDeConflito : KairoExcecao
{
    public ExcecaoDeConflito(string mensagem) : base(mensagem)
    {
    }
}

public sealed class ExcecaoNaoAutorizado : KairoExcecao
{
    public ExcecaoNaoAutorizado(string mensagem) : base(mensagem)
    {
    }
}

public sealed class ExcecaoDeValidacao : KairoExcecao
{
    public IReadOnlyDictionary<string, string[]> Erros { get; }

    public ExcecaoDeValidacao(string mensagem, IDictionary<string, string[]> erros)
        : base(mensagem)
    {
        Erros = new Dictionary<string, string[]>(erros);
    }
}
