using Kairo.Core.DTOs.Anexos;
using Kairo.Core.DTOs.Anotacoes;
using Kairo.Core.DTOs.Autenticacao;
using Kairo.Core.DTOs.Compromissos;
using Kairo.Core.DTOs.EspacosDeTrabalho;
using Kairo.Core.DTOs.Etiquetas;
using Kairo.Core.DTOs.Lembretes;
using Kairo.Core.DTOs.Preferencias;
using Kairo.Core.DTOs.Quadros;
using Kairo.Core.DTOs.Tarefas;
using Kairo.Core.Entidades;

namespace Kairo.Core.Mapeadores;

public static class KairoMapeador
{
    public static UsuarioResumoResponse ParaResponse(this Usuario usuario) =>
        new(usuario.Id, usuario.Nome, usuario.Email ?? string.Empty, usuario.FusoHorario, usuario.EmailConfirmed);

    public static EspacoDeTrabalhoResponse ParaResponse(this EspacoDeTrabalho espaco) =>
        new(
            espaco.Id,
            espaco.Nome,
            espaco.Descricao,
            espaco.Cor,
            espaco.Icone,
            espaco.EhPadrao,
            espaco.DataDeCriacao,
            espaco.DataDeAtualizacao,
            espaco.Versao,
            espaco.SequenciaDeAlteracao,
            espaco.Excluido,
            espaco.DataDeExclusao);

    public static ColunaResponse ParaResponse(this Coluna coluna) =>
        new(
            coluna.Id,
            coluna.QuadroId,
            coluna.Nome,
            coluna.Posicao,
            coluna.EhColunaDeConclusao,
            coluna.DataDeCriacao,
            coluna.DataDeAtualizacao,
            coluna.Versao,
            coluna.SequenciaDeAlteracao,
            coluna.Excluida,
            coluna.DataDeExclusao);

    public static QuadroResponse ParaResponse(this Quadro quadro) =>
        new(
            quadro.Id,
            quadro.EspacoDeTrabalhoId,
            quadro.Nome,
            quadro.Descricao,
            quadro.EhPadrao,
            quadro.Colunas
                .Where(c => !c.Excluida)
                .OrderBy(c => c.Posicao)
                .Select(c => c.ParaResponse())
                .ToList(),
            quadro.DataDeCriacao,
            quadro.DataDeAtualizacao,
            quadro.Versao,
            quadro.SequenciaDeAlteracao,
            quadro.Excluido,
            quadro.DataDeExclusao);

    public static EtiquetaResponse ParaResponse(this Etiqueta etiqueta) =>
        new(
            etiqueta.Id,
            etiqueta.EspacoDeTrabalhoId,
            etiqueta.Nome,
            etiqueta.Cor,
            etiqueta.DataDeCriacao,
            etiqueta.DataDeAtualizacao,
            etiqueta.Versao,
            etiqueta.SequenciaDeAlteracao,
            etiqueta.Excluida,
            etiqueta.DataDeExclusao);

    public static TarefaResponse ParaResponse(this Tarefa tarefa) =>
        new(
            tarefa.Id,
            tarefa.EspacoDeTrabalhoId,
            tarefa.Titulo,
            tarefa.Descricao,
            tarefa.DataDeInicio,
            tarefa.DataDePrazo,
            tarefa.PrazoTemHorario,
            tarefa.Prioridade,
            tarefa.Situacao,
            tarefa.DataDeConclusao,
            tarefa.QuadroId,
            tarefa.ColunaId,
            tarefa.Posicao,
            tarefa.TarefaEtiquetas.Select(te => te.EtiquetaId).ToList(),
            tarefa.DataDeCriacao,
            tarefa.DataDeAtualizacao,
            tarefa.Versao,
            tarefa.SequenciaDeAlteracao,
            tarefa.Excluida,
            tarefa.DataDeExclusao);

    public static CompromissoResponse ParaResponse(this Compromisso compromisso) =>
        new(
            compromisso.Id,
            compromisso.EspacoDeTrabalhoId,
            compromisso.Titulo,
            compromisso.Descricao,
            compromisso.DataDeInicio,
            compromisso.DataDeFim,
            compromisso.DiaInteiro,
            compromisso.Local,
            compromisso.DataDeCriacao,
            compromisso.DataDeAtualizacao,
            compromisso.Versao,
            compromisso.SequenciaDeAlteracao,
            compromisso.Excluido,
            compromisso.DataDeExclusao);

    public static AnotacaoResponse ParaResponse(this Anotacao anotacao) =>
        new(
            anotacao.Id,
            anotacao.EspacoDeTrabalhoId,
            anotacao.Titulo,
            anotacao.Conteudo,
            anotacao.EhCopiaDeConflito,
            anotacao.AnotacaoOrigemId,
            anotacao.DataDeCriacao,
            anotacao.DataDeAtualizacao,
            anotacao.Versao,
            anotacao.SequenciaDeAlteracao,
            anotacao.Excluida,
            anotacao.DataDeExclusao);

    public static LembreteResponse ParaResponse(this Lembrete lembrete) =>
        new(
            lembrete.Id,
            lembrete.EspacoDeTrabalhoId,
            lembrete.TipoAlvo,
            lembrete.AlvoId,
            lembrete.Titulo,
            lembrete.DataHoraDisparo,
            lembrete.Canal,
            lembrete.Ativo,
            lembrete.Disparado,
            lembrete.DataDeDisparo,
            lembrete.DataDeCriacao,
            lembrete.DataDeAtualizacao,
            lembrete.Versao,
            lembrete.SequenciaDeAlteracao,
            lembrete.Excluido,
            lembrete.DataDeExclusao);

    public static AnexoResponse ParaResponse(this Anexo anexo) =>
        new(
            anexo.Id,
            anexo.EspacoDeTrabalhoId,
            anexo.TipoAlvo,
            anexo.AlvoId,
            anexo.NomeOriginal,
            anexo.TipoConteudo,
            anexo.TamanhoEmBytes,
            anexo.HashSha256,
            anexo.DataDeCriacao,
            anexo.DataDeAtualizacao,
            anexo.Versao,
            anexo.SequenciaDeAlteracao,
            anexo.Excluido,
            anexo.DataDeExclusao);

    public static PreferenciaVisualResponse ParaResponse(this PreferenciaVisual preferencia) =>
        new(
            preferencia.Id,
            preferencia.Tema,
            preferencia.EstiloDeSuperficie,
            preferencia.PaletaId,
            preferencia.EfeitosReduzidos,
            preferencia.DataDeAtualizacao,
            preferencia.Versao,
            preferencia.SequenciaDeAlteracao);
}
