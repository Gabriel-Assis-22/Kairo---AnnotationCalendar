using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Enumeradores;

namespace Kairo.Core.Entidades;

public sealed class Tarefa
{
    private readonly List<TarefaEtiqueta> _tarefaEtiquetas = [];

    public Guid Id { get; private set; }
    public Guid UsuarioId { get; private set; }
    public Guid EspacoDeTrabalhoId { get; private set; }
    public string Titulo { get; private set; } = string.Empty;
    public string? Descricao { get; private set; }
    public DateTimeOffset? DataDeInicio { get; private set; }
    public DateTimeOffset? DataDePrazo { get; private set; }
    public bool PrazoTemHorario { get; private set; }
    public PrioridadeTarefa Prioridade { get; private set; } = PrioridadeTarefa.Media;
    public SituacaoTarefa Situacao { get; private set; } = SituacaoTarefa.Pendente;
    public DateTimeOffset? DataDeConclusao { get; private set; }
    public Guid? QuadroId { get; private set; }
    public Guid? ColunaId { get; private set; }
    public int Posicao { get; private set; }
    public DateTimeOffset DataDeCriacao { get; private set; }
    public DateTimeOffset DataDeAtualizacao { get; private set; }
    public int Versao { get; private set; }
    public long SequenciaDeAlteracao { get; private set; }
    public bool Excluida { get; private set; }
    public DateTimeOffset? DataDeExclusao { get; private set; }

    public IReadOnlyCollection<TarefaEtiqueta> TarefaEtiquetas => _tarefaEtiquetas.AsReadOnly();

    private Tarefa()
    {
    }

    public Tarefa(
        Guid id,
        Guid usuarioId,
        Guid espacoDeTrabalhoId,
        string titulo,
        string? descricao,
        DateTimeOffset? dataDeInicio,
        DateTimeOffset? dataDePrazo,
        bool prazoTemHorario,
        PrioridadeTarefa prioridade,
        Guid? quadroId,
        Guid? colunaId,
        int posicao,
        DateTimeOffset agora,
        long sequencia)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ExcecaoDeDominio("O titulo da tarefa e obrigatorio.");

        if (dataDeInicio.HasValue && dataDePrazo.HasValue && dataDePrazo < dataDeInicio)
            throw new ExcecaoDeDominio("A data de prazo nao pode ser anterior a data de inicio.");

        Id = id == Guid.Empty ? Guid.NewGuid() : id;
        UsuarioId = usuarioId;
        EspacoDeTrabalhoId = espacoDeTrabalhoId;
        Titulo = titulo.Trim();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        DataDeInicio = dataDeInicio?.ToUniversalTime();
        DataDePrazo = dataDePrazo?.ToUniversalTime();
        PrazoTemHorario = dataDePrazo.HasValue && prazoTemHorario;
        Prioridade = prioridade;
        Situacao = SituacaoTarefa.Pendente;
        QuadroId = quadroId;
        ColunaId = colunaId;
        Posicao = Math.Max(0, posicao);
        DataDeCriacao = agora;
        DataDeAtualizacao = agora;
        Versao = 1;
        SequenciaDeAlteracao = sequencia;
    }

    public void Atualizar(
        string titulo,
        string? descricao,
        DateTimeOffset? dataDeInicio,
        DateTimeOffset? dataDePrazo,
        bool prazoTemHorario,
        PrioridadeTarefa prioridade,
        SituacaoTarefa situacao,
        Guid? quadroId,
        Guid? colunaId,
        int posicao,
        DateTimeOffset agora,
        long sequencia)
    {
        if (Excluida)
            throw new ExcecaoDeDominio("Nao e possivel alterar uma tarefa excluida.");

        if (string.IsNullOrWhiteSpace(titulo))
            throw new ExcecaoDeDominio("O titulo da tarefa e obrigatorio.");

        if (dataDeInicio.HasValue && dataDePrazo.HasValue && dataDePrazo < dataDeInicio)
            throw new ExcecaoDeDominio("A data de prazo nao pode ser anterior a data de inicio.");

        Titulo = titulo.Trim();
        Descricao = string.IsNullOrWhiteSpace(descricao) ? null : descricao.Trim();
        DataDeInicio = dataDeInicio?.ToUniversalTime();
        DataDePrazo = dataDePrazo?.ToUniversalTime();
        PrazoTemHorario = dataDePrazo.HasValue && prazoTemHorario;
        Prioridade = prioridade;
        QuadroId = quadroId;
        ColunaId = colunaId;
        Posicao = Math.Max(0, posicao);

        if (situacao == SituacaoTarefa.Concluida && Situacao != SituacaoTarefa.Concluida)
            DataDeConclusao = agora;
        else if (situacao != SituacaoTarefa.Concluida)
            DataDeConclusao = null;

        Situacao = situacao;
        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }

    public void MarcarComoConcluida(DateTimeOffset agora, long sequencia, Guid? colunaDeConclusaoId = null)
    {
        if (Excluida)
            throw new ExcecaoDeDominio("Nao e possivel concluir uma tarefa excluida.");

        Situacao = SituacaoTarefa.Concluida;
        DataDeConclusao ??= agora;
        if (colunaDeConclusaoId.HasValue)
            ColunaId = colunaDeConclusaoId.Value;

        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }

    public void Reabrir(DateTimeOffset agora, long sequencia, Guid? colunaInicialId = null)
    {
        if (Excluida)
            throw new ExcecaoDeDominio("Nao e possivel reabrir uma tarefa excluida.");

        Situacao = SituacaoTarefa.Pendente;
        DataDeConclusao = null;
        if (colunaInicialId.HasValue)
            ColunaId = colunaInicialId.Value;

        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }

    public void MoverNoQuadro(
        Guid quadroId,
        Guid colunaId,
        int novaPosicao,
        bool colunaConcluiTarefa,
        DateTimeOffset agora,
        long sequencia)
    {
        if (Excluida)
            throw new ExcecaoDeDominio("Nao e possivel mover uma tarefa excluida.");

        QuadroId = quadroId;
        ColunaId = colunaId;
        Posicao = Math.Max(0, novaPosicao);

        if (colunaConcluiTarefa)
        {
            Situacao = SituacaoTarefa.Concluida;
            DataDeConclusao ??= agora;
        }
        else if (Situacao == SituacaoTarefa.Concluida)
        {
            Situacao = SituacaoTarefa.EmAndamento;
            DataDeConclusao = null;
        }

        DataDeAtualizacao = agora;
        Versao++;
        SequenciaDeAlteracao = sequencia;
    }

    public void DefinirEtiquetas(IEnumerable<Guid> etiquetasIds)
    {
        _tarefaEtiquetas.Clear();
        foreach (var etiquetaId in etiquetasIds.Distinct())
            _tarefaEtiquetas.Add(new TarefaEtiqueta(Id, etiquetaId));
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

public sealed class TarefaEtiqueta
{
    public Guid TarefaId { get; private set; }
    public Guid EtiquetaId { get; private set; }
    public Etiqueta? Etiqueta { get; private set; }

    private TarefaEtiqueta()
    {
    }

    public TarefaEtiqueta(Guid tarefaId, Guid etiquetaId)
    {
        TarefaId = tarefaId;
        EtiquetaId = etiquetaId;
    }
}
