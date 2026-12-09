using Kairo.Core.Comum.Excecoes;

namespace Kairo.Core.Entidades;

public sealed class Compromisso
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid EspacoDeTrabalhoId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public DateTimeOffset DataDeInicio { get; private set; }
    public DateTimeOffset DataDeFim { get; private set; }
    public bool DiaInteiro { get; private set; }
    public string? Local { get; private set; }
    public DateTimeOffset DataDeCriacao { get; private set; }
    public DateTimeOffset DataDeAtualizacao { get; private set; }
    public int Versao { get; private set; }
    public long SequenciaDeAlteracao { get; private set; }
    public bool Excluido { get; private set; }
    public DateTimeOffset? DataDeExclusao { get; private set; }

    private Compromisso()
    {
    }

    public Compromisso(
        Guid id,
        Guid usuarioId,
        Guid espacoDeTrabalhoId,
        string titulo,
        string? descricao,
        DateTimeOffset dataDeInicio,
        DateTimeOffset dataDeFim,
        bool diaInteiro,
        string? local,
        DateTimeOffset agora,
        long sequencia)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ExcecaoDeDominio("O titulo do compromisso e obrigatorio.");

        if (dataDeFim < dataDeInicio)
            throw new ExcecaoDeDominio("A data de termino nao pode ser anterior a data de inicio.");

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        UsuarioId = usuarioId;
        EspacoDeTrabalhoId = espacoDeTrabalhoId;
        Titulo = titulo.Trim();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        DataDeInicio = dataDeInicio.ToUniversalTime();
        DataDeFim = dataDeFim.ToUniversalTime();
        DiaInteiro = diaInteiro;
        Local = string.IsNullOrWhiteSpace(local) ? null : local.Trim();
        DataDeCriacao = agora;
        DataDeAtualizacao = agora;
        Versao = 1;
        SequenciaDeAlteracao = sequencia;
    }

    public void Atualizar(
        string titulo,
        string? descricao,
        DateTimeOffset dataDeInicio,
        DateTimeOffset dataDeFim,
        bool diaInteiro,
        string? local,
        DateTimeOffset agora,
        long sequencia)
    {
        if (Excluido)
            throw new ExcecaoDeDominio("Nao e possivel alterar um compromisso excluido.");

        if (string.IsNullOrWhiteSpace(titulo))
            throw new ExcecaoDeDominio("O titulo do compromisso e obrigatorio.");

        if (dataDeFim < dataDeInicio)
            throw new ExcecaoDeDominio("A data de termino nao pode ser anterior a data de inicio.");

        Titulo = titulo.Trim();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        DataDeInicio = dataDeInicio.ToUniversalTime();
        DataDeFim = dataDeFim.ToUniversalTime();
        DiaInteiro = diaInteiro;
        Local = string.IsNullOrWhiteSpace(local) ? null : local.Trim();
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }

    public void ExcluirLogicamente(DateTimeOffset agora, long sequencia)
    {
        if (Excluido)
            return;

        Excluido = true;
        DataDeExclusao = agora;
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }
}
