namespace Kairo.Core.Enumeradores;

public enum PrioridadeTarefa
{
    Baixa = 1,
    Media = 2,
    Alta = 3,
    Urgente = 4
}

public enum SituacaoTarefa
{
    Pendente = 1,
    EmAndamento = 2,
    Concluida = 3
}

public enum TipoAlvoLembrete
{
    Avulso = 1,
    Tarefa = 2,
    Compromisso = 3
}

public enum CanalLembrete
{
    NoApp = 1,
    Local = 2
}

public enum TipoAlvoAnexo
{
    Tarefa = 1,
    Anotacao = 2,
    Compromisso = 3
}

public enum TemaVisual
{
    Sistema = 1,
    Claro = 2,
    Escuro = 3
}

public enum EstiloDeSuperficie
{
    Padrao = 1,
    Glass = 2
}

public enum TipoEntidadeSincronizacao
{
    EspacoDeTrabalho = 1,
    Quadro = 2,
    Coluna = 3,
    Etiqueta = 4,
    Tarefa = 5,
    Compromisso = 6,
    Anotacao = 7,
    Lembrete = 8,
    Anexo = 9,
    PreferenciaVisual = 10
}

public enum TipoOperacaoSincronizacao
{
    Criar = 1,
    Atualizar = 2,
    Excluir = 3
}

public enum EstadoSincronizacaoOperacao
{
    Aplicada = 1,
    JaProcessada = 2,
    ConflitoMesclado = 3,
    ConflitoCopiaCriada = 4,
    Rejeitada = 5
}
