using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Enumeradores;

namespace Kairo.Core.Entidades;

public sealed class Lembrete
{
    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid EspacoDeTrabalhoId { get; private set; }
    public TipoAlvoLembrete TipoAlvo { get; private set; } = TipoAlvoLembrete.Avulso;
    public Guid? AlvoId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public DateTimeOffset DataHoraDisparo { get; private set; }
    public CanalLembrete Canal { get; private set; } = CanalLembrete.Local;
    public bool Ativo { get; private set; } = true;
    public bool Disparado { get; private set; }
    public DateTimeOffset? DataDeDisparo { get; private set; }
    public DateTimeOffset DataDeCriacao { get; private set; }
    public DateTimeOffset DataDeAtualizacao { get; private set; }
    public int Versao { get; private set; }
    public long SequenciaDeAlteracao { get; private set; }
    public bool Excluido { get; private set; }
    public DateTimeOffset? DataDeExclusao { get; private set; }

    private Lembrete()
    {
    }

    public Lembrete(
        Guid id,
        Guid usuarioId,
        Guid espacoDeTrabalhoId,
        TipoAlvoLembrete tipoAlvo,
        Guid? alvoId,
        string titulo,
        DateTimeOffset dataHoraDisparo,
        CanalLembrete canal,
        DateTimeOffset agora,
        long sequencia)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ExcecaoDeDominio("O titulo do lembrete e obrigatorio.");

        if (tipoAlvo != TipoAlvoLembrete.Avulso && !alvoId.HasValue)
            throw new ExcecaoDeDominio("Informe o registro vinculado ao lembrete.");

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        UsuarioId = usuarioId;
        EspacoDeTrabalhoId = espacoDeTrabalhoId;
        TipoAlvo = tipoAlvo;
        AlvoId = tipoAlvo == TipoAlvoLembrete.Avulso ? null : alvoId;
        Titulo = titulo.Trim();
        DataHoraDisparo = dataHoraDisparo.ToUniversalTime();
        Canal = canal;
        Ativo = true;
        Disparado = false;
        DataDeCriacao = agora;
        DataDeAtualizacao = agora;
        Versao = 1;
        SequenciaDeAlteracao = sequencia;
    }

    public void Atualizar(
        string titulo,
        DateTimeOffset dataHoraDisparo,
        CanalLembrete canal,
        bool ativo,
        DateTimeOffset agora,
        long sequencia)
    {
        if (Excluido)
            throw new ExcecaoDeDominio("Nao e possivel alterar um lembrete excluido.");

        if (string.IsNullOrWhiteSpace(titulo))
            throw new ExcecaoDeDominio("O titulo do lembrete e obrigatorio.");

        var novoHorario = dataHoraDisparo.ToUniversalTime();
        if (novoHorario != DataHoraDisparo && novoHorario > agora)
        {
            Disparado = false;
            DataDeDisparo = null;
        }

        Titulo = titulo.Trim();
        DataHoraDisparo = novoHorario;
        Canal = canal;
        Ativo = ativo;
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }

    public void MarcarComoDisparado(DateTimeOffset agora, long sequencia)
    {
        if (Excluido || Disparado)
            return;

        Disparado = true;
        DataDeDisparo = agora;
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }

    public void ExcluirLogicamente(DateTimeOffset agora, long sequencia)
    {
        if (Excluido)
            return;

        Excluido = true;
        Ativo = false;
        DataDeExclusao = agora;
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }
}
