using Kairo.Core.Comum.Excecoes;

namespace Kairo.Core.Entidades;

public sealed class Quadro
{
    private readonly List<Coluna> _colunas = [];

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid EspacoDeTrabalhoId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public bool EhPadrao { get; private set; }
    public DateTimeOffset DataDeCriacao { get; private set; }
    public DateTimeOffset DataDeAtualizacao { get; private set; }
    public int Versao { get; private set; }
    public long SequenciaDeAlteracao { get; private set; }
    public bool Excluido { get; private set; }
    public DateTimeOffset? DataDeExclusao { get; private set; }

    public IReadOnlyCollection<Coluna> Colunas => _colunas.AsReadOnly();

    private Quadro()
    {
    }

    public Quadro(
        Guid id,
        Guid usuarioId,
        Guid espacoDeTrabalhoId,
        string nome,
        string? descricao,
        bool ehPadrao,
        DateTimeOffset agora,
        long sequencia)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDeDominio("O nome do quadro e obrigatorio.");

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        UsuarioId = usuarioId;
        EspacoDeTrabalhoId = espacoDeTrabalhoId;
        Nome = nome.Trim();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        EhPadrao = ehPadrao;
        DataDeCriacao = agora;
        DataDeAtualizacao = agora;
        Versao = 1;
        SequenciaDeAlteracao = sequencia;
    }

    public void Atualizar(string nome, string? descricao, DateTimeOffset agora, long sequencia)
    {
        if (Excluido)
            throw new ExcecaoDeDominio("Nao e possivel alterar um quadro excluido.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDeDominio("O nome do quadro e obrigatorio.");

        Nome = nome.Trim();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }

    public void ExcluirLogicamente(DateTimeOffset agora, long sequencia)
    {
        if (Excluido)
            return;

        if (EhPadrao)
            throw new ExcecaoDeDominio("O quadro padrao nao pode ser excluido.");

        Excluido = true;
        DataDeExclusao = agora;
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }
}

public sealed class Coluna
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid QuadroId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public int Posicao { get; private set; }
    public bool EhColunaDeConclusao { get; private set; }
    public DateTimeOffset DataDeCriacao { get; private set; }
    public DateTimeOffset DataDeAtualizacao { get; private set; }
    public int Versao { get; private set; }
    public long SequenciaDeAlteracao { get; private set; }
    public bool Excluida { get; private set; }
    public DateTimeOffset? DataDeExclusao { get; private set; }

    private Coluna()
    {
    }

    public Coluna(
        Guid id,
        Guid usuarioId,
        Guid quadroId,
        string nome,
        int posicao,
        bool ehColunaDeConclusao,
        DateTimeOffset agora,
        long sequencia)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDeDominio("O nome da coluna e obrigatorio.");

        if (posicao < 0)
            throw new ExcecaoDeDominio("A posicao da coluna nao pode ser negativa.");

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        UsuarioId = usuarioId;
        QuadroId = quadroId;
        Nome = nome.Trim();
        Posicao = posicao;
        EhColunaDeConclusao = ehColunaDeConclusao;
        DataDeCriacao = agora;
        DataDeAtualizacao = agora;
        Versao = 1;
        SequenciaDeAlteracao = sequencia;
    }

    public void Atualizar(string nome, int posicao, bool ehColunaDeConclusao, DateTimeOffset agora, long sequencia)
    {
        if (Excluida)
            throw new ExcecaoDeDominio("Nao e possivel alterar uma coluna excluida.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDeDominio("O nome da coluna e obrigatorio.");

        if (posicao < 0)
            throw new ExcecaoDeDominio("A posicao da coluna nao pode ser negativa.");

        Nome = nome.Trim();
        Posicao = posicao;
        EhColunaDeConclusao = ehColunaDeConclusao;
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }

    public void ExcluirLogicamente(DateTimeOffset agora, long sequencia)
    {
        if (Excluida)
            return;

        Excluida = true;
        DataDeExclusao = agora;
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }
}
