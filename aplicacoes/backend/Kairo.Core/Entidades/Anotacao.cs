using Kairo.Core.Comum.Excecoes;

namespace Kairo.Core.Entidades;

public sealed class Anotacao
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid EspacoDeTrabalhoId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string Conteudo { get; private set; } = string.Empty;
    public bool EhCopiaDeConflito { get; private set; }
    public Guid? AnotacaoOrigemId { get; private set; }
    public DateTimeOffset DataDeCriacao { get; private set; }
    public DateTimeOffset DataDeAtualizacao { get; private set; }
    public int Versao { get; private set; }
    public long SequenciaDeAlteracao { get; private set; }
    public bool Excluida { get; private set; }
    public DateTimeOffset? DataDeExclusao { get; private set; }

    private Anotacao()
    {
    }

    public Anotacao(
        Guid id,
        Guid usuarioId,
        Guid espacoDeTrabalhoId,
        string titulo,
        string? conteudo,
        DateTimeOffset agora,
        long sequencia,
        bool ehCopiaDeConflito = false,
        Guid? anotacaoOrigemId = null)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ExcecaoDeDominio("O titulo da anotacao e obrigatorio.");

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        UsuarioId = usuarioId;
        EspacoDeTrabalhoId = espacoDeTrabalhoId;
        Titulo = titulo.Trim();
        Conteudo = conteudo ?? string.Empty;
        EhCopiaDeConflito = ehCopiaDeConflito;
        AnotacaoOrigemId = anotacaoOrigemId;
        DataDeCriacao = agora;
        DataDeAtualizacao = agora;
        Versao = 1;
        SequenciaDeAlteracao = sequencia;
    }

    public void Atualizar(string titulo, string? conteudo, DateTimeOffset agora, long sequencia)
    {
        if (Excluida)
            throw new ExcecaoDeDominio("Nao e possivel alterar uma anotacao excluida.");

        if (string.IsNullOrWhiteSpace(titulo))
            throw new ExcecaoDeDominio("O titulo da anotacao e obrigatorio.");

        Titulo = titulo.Trim();
        Conteudo = conteudo ?? string.Empty;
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
