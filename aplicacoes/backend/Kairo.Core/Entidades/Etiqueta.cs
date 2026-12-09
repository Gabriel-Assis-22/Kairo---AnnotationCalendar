using Kairo.Core.Comum.Excecoes;

namespace Kairo.Core.Entidades;

public sealed class Etiqueta
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid EspacoDeTrabalhoId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string Cor { get; private set; } = "#0F766E";
    public DateTimeOffset DataDeCriacao { get; private set; }
    public DateTimeOffset DataDeAtualizacao { get; private set; }
    public int Versao { get; private set; }
    public long SequenciaDeAlteracao { get; private set; }
    public bool Excluida { get; private set; }
    public DateTimeOffset? DataDeExclusao { get; private set; }

    private Etiqueta()
    {
    }

    public Etiqueta(
        Guid id,
        Guid usuarioId,
        Guid espacoDeTrabalhoId,
        string nome,
        string? cor,
        DateTimeOffset agora,
        long sequencia)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDeDominio("O nome da etiqueta e obrigatorio.");

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        UsuarioId = usuarioId;
        EspacoDeTrabalhoId = espacoDeTrabalhoId;
        Nome = nome.Trim();
        Cor = string.IsNullOrWhiteSpace(cor) ? "#0F766E" : cor.Trim();
        DataDeCriacao = agora;
        DataDeAtualizacao = agora;
        Versao = 1;
        SequenciaDeAlteracao = sequencia;
    }

    public void Atualizar(string nome, string? cor, DateTimeOffset agora, long sequencia)
    {
        if (Excluida)
            throw new ExcecaoDeDominio("Nao e possivel alterar uma etiqueta excluida.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDeDominio("O nome da etiqueta e obrigatorio.");

        Nome = nome.Trim();
        if (!string.IsNullOrWhiteSpace(cor))
            Cor = cor.Trim();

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
