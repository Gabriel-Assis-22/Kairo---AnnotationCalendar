using Kairo.Core.Comum.Excecoes;

namespace Kairo.Core.Entidades;

public sealed class EspacoDeTrabalho
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public string Nome { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public string Cor { get; private set; } = "#2563EB";
    public string Icone { get; private set; } = "folder-outline";
    public bool EhPadrao { get; private set; }
    public DateTimeOffset DataDeCriacao { get; private set; }
    public DateTimeOffset DataDeAtualizacao { get; private set; }
    public int Versao { get; private set; }
    public long SequenciaDeAlteracao { get; private set; }
    public bool Excluido { get; private set; }
    public DateTimeOffset? DataDeExclusao { get; private set; }

    private EspacoDeTrabalho()
    {
    }

    public EspacoDeTrabalho(
        Guid id,
        Guid usuarioId,
        string nome,
        string? descricao,
        string? cor,
        string? icone,
        bool ehPadrao,
        DateTimeOffset agora,
        long sequencia)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDeDominio("O nome do espaco de trabalho e obrigatorio.");

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        UsuarioId = usuarioId;
        Nome = nome.Trim();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        Cor = string.IsNullOrWhiteSpace(cor) ? "#2563EB" : cor.Trim();
        Icone = string.IsNullOrWhiteSpace(icone) ? "folder-outline" : icone.Trim();
        EhPadrao = ehPadrao;
        DataDeCriacao = agora;
        DataDeAtualizacao = agora;
        Versao = 1;
        SequenciaDeAlteracao = sequencia;
    }

    public void Atualizar(
        string nome,
        string? descricao,
        string? cor,
        string? icone,
        DateTimeOffset agora,
        long sequencia)
    {
        if (Excluido)
            throw new ExcecaoDeDominio("Nao e possivel alterar um espaco de trabalho excluido.");

        if (string.IsNullOrWhiteSpace(nome))
            throw new ExcecaoDeDominio("O nome do espaco de trabalho e obrigatorio.");

        Nome = nome.Trim();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        if (!string.IsNullOrWhiteSpace(cor))
            Cor = cor.Trim();
        if (!string.IsNullOrWhiteSpace(icone))
            Icone = icone.Trim();

        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }

    public void ExcluirLogicamente(DateTimeOffset agora, long sequencia)
    {
        if (Excluido)
            return;

        if (EhPadrao)
            throw new ExcecaoDeDominio("O espaco de trabalho padrao nao pode ser excluido.");

        Excluido = true;
        DataDeExclusao = agora;
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }
}
