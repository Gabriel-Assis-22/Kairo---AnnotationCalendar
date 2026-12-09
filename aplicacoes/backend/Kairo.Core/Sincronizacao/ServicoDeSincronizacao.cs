using System.Text.Json;
using System.Text.Json.Serialization;
using FluentValidation;
using Kairo.Core.Comum.Constantes;
using Kairo.Core.Comum.Excecoes;
using Kairo.Core.Dados;
using Kairo.Core.DTOs.Anexos;
using Kairo.Core.DTOs.Anotacoes;
using Kairo.Core.DTOs.Compromissos;
using Kairo.Core.DTOs.EspacosDeTrabalho;
using Kairo.Core.DTOs.Etiquetas;
using Kairo.Core.DTOs.Lembretes;
using Kairo.Core.DTOs.Preferencias;
using Kairo.Core.DTOs.Quadros;
using Kairo.Core.DTOs.Sincronizacao;
using Kairo.Core.DTOs.Tarefas;
using Kairo.Core.Entidades;
using Kairo.Core.Enumeradores;
using Kairo.Core.Interfaces.Servicos;
using Kairo.Core.Mapeadores;
using Kairo.Core.Validacoes;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Kairo.Core.Sincronizacao;

public sealed class ServicoDeSincronizacao : IServicoDeSincronizacao
{
    private static readonly JsonSerializerOptions OpcoesJson = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly KairoDbContext _contexto;
    private readonly TimeProvider _relogio;
    private readonly IValidator<PushSincronizacaoRequest> _validadorPush;
    private readonly ILogger<ServicoDeSincronizacao> _logger;

    public ServicoDeSincronizacao(
        KairoDbContext contexto,
        TimeProvider relogio,
        IValidator<PushSincronizacaoRequest> validadorPush,
        ILogger<ServicoDeSincronizacao> logger)
    {
        _contexto = contexto;
        _relogio = relogio;
        _validadorPush = validadorPush;
        _logger = logger;
    }

    public async Task<PushSincronizacaoResponse> ProcessarPushAsync(
        Guid usuarioId,
        PushSincronizacaoRequest request,
        CancellationToken cancellationToken)
    {
        await ValidadorHelper.ValidarAsync(_validadorPush, request, cancellationToken);

        var agora = _relogio.GetUtcNow();
        var resultados = new List<ResultadoOperacaoPushResponse>(request.Operacoes.Count);
        var conflitos = 0;
        var rejeitadas = 0;

        _logger.LogInformation(
            "Iniciando push de sincronizacao para usuario {UsuarioId} dispositivo {DispositivoId} com {Quantidade} operacoes.",
            usuarioId,
            request.DispositivoId,
            request.Operacoes.Count);

        foreach (var operacao in request.Operacoes)
        {
            var jaProcessada = await _contexto.OperacoesSincronizacaoProcessadas
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    o => o.UsuarioId == usuarioId
                        && o.IdOperacao == operacao.IdOperacao
                        && o.Estado != EstadoSincronizacaoOperacao.Rejeitada,
                    cancellationToken);

            if (jaProcessada is not null)
            {
                resultados.Add(new ResultadoOperacaoPushResponse(
                    operacao.IdOperacao,
                    operacao.TipoEntidade,
                    operacao.EntidadeId,
                    EstadoSincronizacaoOperacao.JaProcessada,
                    null,
                    null,
                    null,
                    "Operacao ja processada anteriormente (idempotencia)."));
                continue;
            }

            ResultadoOperacaoPushResponse resultado;
            try
            {
                resultado = await AplicarOperacaoAsync(usuarioId, operacao, agora, cancellationToken);
            }
            catch (KairoExcecao ex)
            {
                rejeitadas++;
                resultado = new ResultadoOperacaoPushResponse(
                    operacao.IdOperacao,
                    operacao.TipoEntidade,
                    operacao.EntidadeId,
                    EstadoSincronizacaoOperacao.Rejeitada,
                    null,
                    null,
                    null,
                    ex.Message);
            }

            if (resultado.Estado is EstadoSincronizacaoOperacao.ConflitoMesclado or EstadoSincronizacaoOperacao.ConflitoCopiaCriada)
                conflitos++;

            // Registra na tabela de idempotencia apenas operacoes efetivamente aplicadas,
            // permitindo que operacoes rejeitadas possam ser corrigidas e reenviadas.
            if (resultado.Estado != EstadoSincronizacaoOperacao.Rejeitada)
            {
                var registro = new OperacaoSincronizacaoProcessada(
                    usuarioId,
                    operacao.IdOperacao,
                    request.DispositivoId,
                    operacao.TipoEntidade,
                    operacao.EntidadeId,
                    resultado.Estado,
                    JsonSerializer.Serialize(resultado, OpcoesJson),
                    agora);

                await _contexto.OperacoesSincronizacaoProcessadas.AddAsync(registro, cancellationToken);
                await _contexto.SaveChangesAsync(cancellationToken);
            }

            resultados.Add(resultado);
        }

        var cursorAtual = await ObterMaiorSequenciaDoUsuarioAsync(usuarioId, cancellationToken);

        _logger.LogInformation(
            "Push concluido para usuario {UsuarioId}: {Total} operacoes, {Conflitos} conflitos, {Rejeitadas} rejeitadas.",
            usuarioId,
            resultados.Count,
            conflitos,
            rejeitadas);

        return new PushSincronizacaoResponse(agora, cursorAtual, resultados);
    }

    public async Task<PullSincronizacaoResponse> ObterPullAsync(
        Guid usuarioId,
        long cursor,
        int limite,
        CancellationToken cancellationToken)
    {
        var limiteSeguro = Math.Clamp(limite, 1, KairoConstantes.LimiteItensPull);
        var buscaPorTabela = limiteSeguro + 1;

        var espacos = await _contexto.EspacosDeTrabalho.AsNoTracking()
            .Where(e => e.UsuarioId == usuarioId && e.SequenciaDeAlteracao > cursor)
            .OrderBy(e => e.SequenciaDeAlteracao).Take(buscaPorTabela).ToListAsync(cancellationToken);

        var quadros = await _contexto.Quadros.AsNoTracking()
            .Include(q => q.Colunas)
            .Where(q => q.UsuarioId == usuarioId && q.SequenciaDeAlteracao > cursor)
            .OrderBy(q => q.SequenciaDeAlteracao).Take(buscaPorTabela).ToListAsync(cancellationToken);

        var colunas = await _contexto.Colunas.AsNoTracking()
            .Where(c => c.UsuarioId == usuarioId && c.SequenciaDeAlteracao > cursor)
            .OrderBy(c => c.SequenciaDeAlteracao).Take(buscaPorTabela).ToListAsync(cancellationToken);

        var etiquetas = await _contexto.Etiquetas.AsNoTracking()
            .Where(e => e.UsuarioId == usuarioId && e.SequenciaDeAlteracao > cursor)
            .OrderBy(e => e.SequenciaDeAlteracao).Take(buscaPorTabela).ToListAsync(cancellationToken);

        var tarefas = await _contexto.Tarefas.AsNoTracking()
            .Include(t => t.TarefaEtiquetas)
            .Where(t => t.UsuarioId == usuarioId && t.SequenciaDeAlteracao > cursor)
            .OrderBy(t => t.SequenciaDeAlteracao).Take(buscaPorTabela).ToListAsync(cancellationToken);

        var compromissos = await _contexto.Compromissos.AsNoTracking()
            .Where(c => c.UsuarioId == usuarioId && c.SequenciaDeAlteracao > cursor)
            .OrderBy(c => c.SequenciaDeAlteracao).Take(buscaPorTabela).ToListAsync(cancellationToken);

        var anotacoes = await _contexto.Anotacoes.AsNoTracking()
            .Where(a => a.UsuarioId == usuarioId && a.SequenciaDeAlteracao > cursor)
            .OrderBy(a => a.SequenciaDeAlteracao).Take(buscaPorTabela).ToListAsync(cancellationToken);

        var lembretes = await _contexto.Lembretes.AsNoTracking()
            .Where(l => l.UsuarioId == usuarioId && l.SequenciaDeAlteracao > cursor)
            .OrderBy(l => l.SequenciaDeAlteracao).Take(buscaPorTabela).ToListAsync(cancellationToken);

        var anexos = await _contexto.Anexos.AsNoTracking()
            .Where(a => a.UsuarioId == usuarioId && a.SequenciaDeAlteracao > cursor)
            .OrderBy(a => a.SequenciaDeAlteracao).Take(buscaPorTabela).ToListAsync(cancellationToken);

        var preferencia = await _contexto.PreferenciasVisuais.AsNoTracking()
            .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId && p.SequenciaDeAlteracao > cursor, cancellationToken);

        // Coleta todas as sequencias para paginacao sem lacunas entre todas as tabelas.
        var todasSequencias = new List<long>();
        todasSequencias.AddRange(espacos.Select(x => x.SequenciaDeAlteracao));
        todasSequencias.AddRange(quadros.Select(x => x.SequenciaDeAlteracao));
        todasSequencias.AddRange(colunas.Select(x => x.SequenciaDeAlteracao));
        todasSequencias.AddRange(etiquetas.Select(x => x.SequenciaDeAlteracao));
        todasSequencias.AddRange(tarefas.Select(x => x.SequenciaDeAlteracao));
        todasSequencias.AddRange(compromissos.Select(x => x.SequenciaDeAlteracao));
        todasSequencias.AddRange(anotacoes.Select(x => x.SequenciaDeAlteracao));
        todasSequencias.AddRange(lembretes.Select(x => x.SequenciaDeAlteracao));
        todasSequencias.AddRange(anexos.Select(x => x.SequenciaDeAlteracao));
        if (preferencia is not null)
            todasSequencias.Add(preferencia.SequenciaDeAlteracao);

        todasSequencias.Sort();

        var temMais = todasSequencias.Count > limiteSeguro;
        var novoCursor = todasSequencias.Count == 0
            ? cursor
            : temMais
                ? todasSequencias[limiteSeguro - 1]
                : todasSequencias[^1];

        return new PullSincronizacaoResponse(
            cursor,
            novoCursor,
            temMais,
            _relogio.GetUtcNow(),
            espacos.Where(x => x.SequenciaDeAlteracao <= novoCursor).Select(x => x.ParaResponse()).ToList(),
            quadros.Where(x => x.SequenciaDeAlteracao <= novoCursor).Select(x => x.ParaResponse()).ToList(),
            colunas.Where(x => x.SequenciaDeAlteracao <= novoCursor).Select(x => x.ParaResponse()).ToList(),
            etiquetas.Where(x => x.SequenciaDeAlteracao <= novoCursor).Select(x => x.ParaResponse()).ToList(),
            tarefas.Where(x => x.SequenciaDeAlteracao <= novoCursor).Select(x => x.ParaResponse()).ToList(),
            compromissos.Where(x => x.SequenciaDeAlteracao <= novoCursor).Select(x => x.ParaResponse()).ToList(),
            anotacoes.Where(x => x.SequenciaDeAlteracao <= novoCursor).Select(x => x.ParaResponse()).ToList(),
            lembretes.Where(x => x.SequenciaDeAlteracao <= novoCursor).Select(x => x.ParaResponse()).ToList(),
            anexos.Where(x => x.SequenciaDeAlteracao <= novoCursor).Select(x => x.ParaResponse()).ToList(),
            preferencia is not null && preferencia.SequenciaDeAlteracao <= novoCursor ? preferencia.ParaResponse() : null);
    }

    private async Task<ResultadoOperacaoPushResponse> AplicarOperacaoAsync(
        Guid usuarioId,
        OperacaoPushRequest op,
        DateTimeOffset agora,
        CancellationToken cancellationToken)
    {
        return op.TipoEntidade switch
        {
            TipoEntidadeSincronizacao.EspacoDeTrabalho => await SincronizarEspacoAsync(usuarioId, op, agora, cancellationToken),
            TipoEntidadeSincronizacao.Quadro => await SincronizarQuadroAsync(usuarioId, op, agora, cancellationToken),
            TipoEntidadeSincronizacao.Coluna => await SincronizarColunaAsync(usuarioId, op, agora, cancellationToken),
            TipoEntidadeSincronizacao.Etiqueta => await SincronizarEtiquetaAsync(usuarioId, op, agora, cancellationToken),
            TipoEntidadeSincronizacao.Tarefa => await SincronizarTarefaAsync(usuarioId, op, agora, cancellationToken),
            TipoEntidadeSincronizacao.Compromisso => await SincronizarCompromissoAsync(usuarioId, op, agora, cancellationToken),
            TipoEntidadeSincronizacao.Anotacao => await SincronizarAnotacaoAsync(usuarioId, op, agora, cancellationToken),
            TipoEntidadeSincronizacao.Lembrete => await SincronizarLembreteAsync(usuarioId, op, agora, cancellationToken),
            TipoEntidadeSincronizacao.Anexo => await SincronizarAnexoAsync(usuarioId, op, agora, cancellationToken),
            TipoEntidadeSincronizacao.PreferenciaVisual => await SincronizarPreferenciaAsync(usuarioId, op, agora, cancellationToken),
            _ => throw new ExcecaoDeDominio("Tipo de entidade nao suportado para sincronizacao.")
        };
    }

    private async Task<ResultadoOperacaoPushResponse> SincronizarEspacoAsync(
        Guid usuarioId, OperacaoPushRequest op, DateTimeOffset agora, CancellationToken ct)
    {
        var atual = await _contexto.EspacosDeTrabalho
            .FirstOrDefaultAsync(e => e.UsuarioId == usuarioId && e.Id == op.EntidadeId, ct);
        var seq = await _contexto.ObterProximaSequenciaAsync(ct);

        if (op.TipoOperacao == TipoOperacaoSincronizacao.Excluir)
        {
            if (atual is null)
                return Aplicada(op, 1, seq);

            atual.ExcluirLogicamente(agora, seq);
            return Aplicada(op, atual.Versao, seq);
        }

        var dto = DesserializarPayload<PayloadEspacoSync>(op.Payload);
        if (atual is null)
        {
            var novo = new EspacoDeTrabalho(op.EntidadeId, usuarioId, dto.Nome, dto.Descricao, dto.Cor, dto.Icone, false, agora, seq);
            await _contexto.EspacosDeTrabalho.AddAsync(novo, ct);
            return Aplicada(op, novo.Versao, seq);
        }

        if (atual.Excluido)
            return RejeitadaExcluida(op);

        var houveConflito = op.VersaoEsperada > 0 && op.VersaoEsperada < atual.Versao;
        atual.Atualizar(dto.Nome, dto.Descricao, dto.Cor, dto.Icone, agora, seq);
        return houveConflito ? ConflitoMesclado(op, atual.Versao, seq) : Aplicada(op, atual.Versao, seq);
    }

    private async Task<ResultadoOperacaoPushResponse> SincronizarQuadroAsync(
        Guid usuarioId, OperacaoPushRequest op, DateTimeOffset agora, CancellationToken ct)
    {
        var atual = await _contexto.Quadros
            .FirstOrDefaultAsync(q => q.UsuarioId == usuarioId && q.Id == op.EntidadeId, ct);
        var seq = await _contexto.ObterProximaSequenciaAsync(ct);

        if (op.TipoOperacao == TipoOperacaoSincronizacao.Excluir)
        {
            if (atual is null)
                return Aplicada(op, 1, seq);

            atual.ExcluirLogicamente(agora, seq);
            return Aplicada(op, atual.Versao, seq);
        }

        var dto = DesserializarPayload<PayloadQuadroSync>(op.Payload);
        if (atual is null)
        {
            await GarantirEspacoDoUsuarioAsync(usuarioId, dto.EspacoDeTrabalhoId, ct);
            var novo = new Quadro(op.EntidadeId, usuarioId, dto.EspacoDeTrabalhoId, dto.Nome, dto.Descricao, false, agora, seq);
            await _contexto.Quadros.AddAsync(novo, ct);
            return Aplicada(op, novo.Versao, seq);
        }

        if (atual.Excluido)
            return RejeitadaExcluida(op);

        var houveConflito = op.VersaoEsperada > 0 && op.VersaoEsperada < atual.Versao;
        atual.Atualizar(dto.Nome, dto.Descricao, agora, seq);
        return houveConflito ? ConflitoMesclado(op, atual.Versao, seq) : Aplicada(op, atual.Versao, seq);
    }

    private async Task<ResultadoOperacaoPushResponse> SincronizarColunaAsync(
        Guid usuarioId, OperacaoPushRequest op, DateTimeOffset agora, CancellationToken ct)
    {
        var atual = await _contexto.Colunas
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Id == op.EntidadeId, ct);
        var seq = await _contexto.ObterProximaSequenciaAsync(ct);

        if (op.TipoOperacao == TipoOperacaoSincronizacao.Excluir)
        {
            if (atual is null)
                return Aplicada(op, 1, seq);

            atual.ExcluirLogicamente(agora, seq);
            return Aplicada(op, atual.Versao, seq);
        }

        var dto = DesserializarPayload<PayloadColunaSync>(op.Payload);
        if (atual is null)
        {
            var quadroExiste = await _contexto.Quadros.AsNoTracking()
                .AnyAsync(q => q.UsuarioId == usuarioId && q.Id == dto.QuadroId && !q.Excluido, ct);
            if (!quadroExiste)
                throw new ExcecaoNaoEncontrado("Quadro da coluna nao encontrado.");

            var nova = new Coluna(op.EntidadeId, usuarioId, dto.QuadroId, dto.Nome, dto.Posicao, dto.EhColunaDeConclusao, agora, seq);
            await _contexto.Colunas.AddAsync(nova, ct);
            return Aplicada(op, nova.Versao, seq);
        }

        if (atual.Excluida)
            return RejeitadaExcluida(op);

        var houveConflito = op.VersaoEsperada > 0 && op.VersaoEsperada < atual.Versao;
        atual.Atualizar(dto.Nome, dto.Posicao, dto.EhColunaDeConclusao, agora, seq);
        return houveConflito ? ConflitoMesclado(op, atual.Versao, seq) : Aplicada(op, atual.Versao, seq);
    }

    private async Task<ResultadoOperacaoPushResponse> SincronizarEtiquetaAsync(
        Guid usuarioId, OperacaoPushRequest op, DateTimeOffset agora, CancellationToken ct)
    {
        var atual = await _contexto.Etiquetas
            .FirstOrDefaultAsync(e => e.UsuarioId == usuarioId && e.Id == op.EntidadeId, ct);
        var seq = await _contexto.ObterProximaSequenciaAsync(ct);

        if (op.TipoOperacao == TipoOperacaoSincronizacao.Excluir)
        {
            if (atual is null)
                return Aplicada(op, 1, seq);

            atual.ExcluirLogicamente(agora, seq);
            return Aplicada(op, atual.Versao, seq);
        }

        var dto = DesserializarPayload<PayloadEtiquetaSync>(op.Payload);
        if (atual is null)
        {
            await GarantirEspacoDoUsuarioAsync(usuarioId, dto.EspacoDeTrabalhoId, ct);
            var nova = new Etiqueta(op.EntidadeId, usuarioId, dto.EspacoDeTrabalhoId, dto.Nome, dto.Cor, agora, seq);
            await _contexto.Etiquetas.AddAsync(nova, ct);
            return Aplicada(op, nova.Versao, seq);
        }

        if (atual.Excluida)
            return RejeitadaExcluida(op);

        var houveConflito = op.VersaoEsperada > 0 && op.VersaoEsperada < atual.Versao;
        atual.Atualizar(dto.Nome, dto.Cor, agora, seq);
        return houveConflito ? ConflitoMesclado(op, atual.Versao, seq) : Aplicada(op, atual.Versao, seq);
    }

    private async Task<ResultadoOperacaoPushResponse> SincronizarTarefaAsync(
        Guid usuarioId, OperacaoPushRequest op, DateTimeOffset agora, CancellationToken ct)
    {
        var atual = await _contexto.Tarefas
            .Include(t => t.TarefaEtiquetas)
            .FirstOrDefaultAsync(t => t.UsuarioId == usuarioId && t.Id == op.EntidadeId, ct);
        var seq = await _contexto.ObterProximaSequenciaAsync(ct);

        if (op.TipoOperacao == TipoOperacaoSincronizacao.Excluir)
        {
            if (atual is null)
                return Aplicada(op, 1, seq);

            atual.ExcluirLogicamente(agora, seq);
            return Aplicada(op, atual.Versao, seq);
        }

        var dto = DesserializarPayload<PayloadTarefaSync>(op.Payload);
        if (atual is null)
        {
            await GarantirEspacoDoUsuarioAsync(usuarioId, dto.EspacoDeTrabalhoId, ct);
            var nova = new Tarefa(
                op.EntidadeId,
                usuarioId,
                dto.EspacoDeTrabalhoId,
                dto.Titulo,
                dto.Descricao,
                dto.DataDeInicio,
                dto.DataDePrazo,
                dto.PrazoTemHorario,
                dto.Prioridade,
                dto.QuadroId,
                dto.ColunaId,
                dto.Posicao,
                agora,
                seq);

            if (dto.Situacao == SituacaoTarefa.Concluida)
                nova.MarcarComoConcluida(agora, seq, dto.ColunaId);

            if (dto.EtiquetasIds is { Count: > 0 })
            {
                var validas = await FiltrarEtiquetasValidasAsync(usuarioId, dto.EtiquetasIds, ct);
                nova.DefinirEtiquetas(validas);
            }

            await _contexto.Tarefas.AddAsync(nova, ct);
            return Aplicada(op, nova.Versao, seq);
        }

        if (atual.Excluida)
            return RejeitadaExcluida(op);

        var houveConflito = op.VersaoEsperada > 0 && op.VersaoEsperada < atual.Versao;
        var campos = op.CamposAlterados is { Count: > 0 }
            ? new HashSet<string>(op.CamposAlterados, StringComparer.OrdinalIgnoreCase)
            : null;

        // Mescla controlada quando o cliente informa apenas os campos realmente modificados offline.
        var titulo = campos is null || campos.Contains("titulo") ? dto.Titulo : atual.Titulo;
        var descricao = campos is null || campos.Contains("descricao") ? dto.Descricao : atual.Descricao;
        var inicio = campos is null || campos.Contains("dataDeInicio") ? dto.DataDeInicio : atual.DataDeInicio;
        var prazo = campos is null || campos.Contains("dataDePrazo") ? dto.DataDePrazo : atual.DataDePrazo;
        var temHorario = campos is null || campos.Contains("prazoTemHorario") ? dto.PrazoTemHorario : atual.PrazoTemHorario;
        var prioridade = campos is null || campos.Contains("prioridade") ? dto.Prioridade : atual.Prioridade;
        var situacao = campos is null || campos.Contains("situacao") ? dto.Situacao : atual.Situacao;
        var quadroId = campos is null || campos.Contains("quadroId") ? dto.QuadroId : atual.QuadroId;
        var colunaId = campos is null || campos.Contains("colunaId") ? dto.ColunaId : atual.ColunaId;
        var posicao = campos is null || campos.Contains("posicao") ? dto.Posicao : atual.Posicao;

        atual.Atualizar(titulo, descricao, inicio, prazo, temHorario, prioridade, situacao, quadroId, colunaId, posicao, agora, seq);

        if ((campos is null || campos.Contains("etiquetasIds")) && dto.EtiquetasIds is not null)
        {
            var validas = await FiltrarEtiquetasValidasAsync(usuarioId, dto.EtiquetasIds, ct);
            atual.DefinirEtiquetas(validas);
        }

        return houveConflito ? ConflitoMesclado(op, atual.Versao, seq) : Aplicada(op, atual.Versao, seq);
    }

    private async Task<ResultadoOperacaoPushResponse> SincronizarCompromissoAsync(
        Guid usuarioId, OperacaoPushRequest op, DateTimeOffset agora, CancellationToken ct)
    {
        var atual = await _contexto.Compromissos
            .FirstOrDefaultAsync(c => c.UsuarioId == usuarioId && c.Id == op.EntidadeId, ct);
        var seq = await _contexto.ObterProximaSequenciaAsync(ct);

        if (op.TipoOperacao == TipoOperacaoSincronizacao.Excluir)
        {
            if (atual is null)
                return Aplicada(op, 1, seq);

            atual.ExcluirLogicamente(agora, seq);
            return Aplicada(op, atual.Versao, seq);
        }

        var dto = DesserializarPayload<PayloadCompromissoSync>(op.Payload);
        if (atual is null)
        {
            await GarantirEspacoDoUsuarioAsync(usuarioId, dto.EspacoDeTrabalhoId, ct);
            var novo = new Compromisso(
                op.EntidadeId,
                usuarioId,
                dto.EspacoDeTrabalhoId,
                dto.Titulo,
                dto.Descricao,
                dto.DataDeInicio,
                dto.DataDeFim,
                dto.DiaInteiro,
                dto.Local,
                agora,
                seq);
            await _contexto.Compromissos.AddAsync(novo, ct);
            return Aplicada(op, novo.Versao, seq);
        }

        if (atual.Excluido)
            return RejeitadaExcluida(op);

        var houveConflito = op.VersaoEsperada > 0 && op.VersaoEsperada < atual.Versao;
        atual.Atualizar(dto.Titulo, dto.Descricao, dto.DataDeInicio, dto.DataDeFim, dto.DiaInteiro, dto.Local, agora, seq);
        return houveConflito ? ConflitoMesclado(op, atual.Versao, seq) : Aplicada(op, atual.Versao, seq);
    }

    private async Task<ResultadoOperacaoPushResponse> SincronizarAnotacaoAsync(
        Guid usuarioId, OperacaoPushRequest op, DateTimeOffset agora, CancellationToken ct)
    {
        var atual = await _contexto.Anotacoes
            .FirstOrDefaultAsync(a => a.UsuarioId == usuarioId && a.Id == op.EntidadeId, ct);
        var seq = await _contexto.ObterProximaSequenciaAsync(ct);

        if (op.TipoOperacao == TipoOperacaoSincronizacao.Excluir)
        {
            if (atual is null)
                return Aplicada(op, 1, seq);

            atual.ExcluirLogicamente(agora, seq);
            return Aplicada(op, atual.Versao, seq);
        }

        var dto = DesserializarPayload<PayloadAnotacaoSync>(op.Payload);
        if (atual is null)
        {
            await GarantirEspacoDoUsuarioAsync(usuarioId, dto.EspacoDeTrabalhoId, ct);
            var nova = new Anotacao(op.EntidadeId, usuarioId, dto.EspacoDeTrabalhoId, dto.Titulo, dto.Conteudo, agora, seq);
            await _contexto.Anotacoes.AddAsync(nova, ct);
            return Aplicada(op, nova.Versao, seq);
        }

        if (atual.Excluida)
            return RejeitadaExcluida(op);

        // Regra obrigatoria para anotacoes extensas: preservar versao conflitante como nova copia.
        var houveConflitoDeConteudo = op.VersaoEsperada > 0
            && op.VersaoEsperada < atual.Versao
            && !string.Equals(atual.Conteudo, dto.Conteudo ?? string.Empty, StringComparison.Ordinal);

        if (houveConflitoDeConteudo)
        {
            var tituloCopia = $"{dto.Titulo.Trim()} (Conflito {agora:dd/MM HH:mm})";
            if (tituloCopia.Length > 200)
                tituloCopia = tituloCopia[..200];

            var copia = new Anotacao(
                Guid.NewGuid(),
                usuarioId,
                atual.EspacoDeTrabalhoId,
                tituloCopia,
                dto.Conteudo,
                agora,
                seq,
                ehCopiaDeConflito: true,
                anotacaoOrigemId: atual.Id);

            await _contexto.Anotacoes.AddAsync(copia, ct);

            return new ResultadoOperacaoPushResponse(
                op.IdOperacao,
                op.TipoEntidade,
                op.EntidadeId,
                EstadoSincronizacaoOperacao.ConflitoCopiaCriada,
                atual.Versao,
                seq,
                copia.Id,
                "Conflito detectado na anotacao: a versao divergente foi preservada como copia.");
        }

        atual.Atualizar(dto.Titulo, dto.Conteudo, agora, seq);
        return Aplicada(op, atual.Versao, seq);
    }

    private async Task<ResultadoOperacaoPushResponse> SincronizarLembreteAsync(
        Guid usuarioId, OperacaoPushRequest op, DateTimeOffset agora, CancellationToken ct)
    {
        var atual = await _contexto.Lembretes
            .FirstOrDefaultAsync(l => l.UsuarioId == usuarioId && l.Id == op.EntidadeId, ct);
        var seq = await _contexto.ObterProximaSequenciaAsync(ct);

        if (op.TipoOperacao == TipoOperacaoSincronizacao.Excluir)
        {
            if (atual is null)
                return Aplicada(op, 1, seq);

            atual.ExcluirLogicamente(agora, seq);
            return Aplicada(op, atual.Versao, seq);
        }

        var dto = DesserializarPayload<PayloadLembreteSync>(op.Payload);
        if (atual is null)
        {
            await GarantirEspacoDoUsuarioAsync(usuarioId, dto.EspacoDeTrabalhoId, ct);
            var novo = new Lembrete(
                op.EntidadeId,
                usuarioId,
                dto.EspacoDeTrabalhoId,
                dto.TipoAlvo,
                dto.AlvoId,
                dto.Titulo,
                dto.DataHoraDisparo,
                dto.Canal,
                agora,
                seq);
            await _contexto.Lembretes.AddAsync(novo, ct);
            return Aplicada(op, novo.Versao, seq);
        }

        if (atual.Excluido)
            return RejeitadaExcluida(op);

        var houveConflito = op.VersaoEsperada > 0 && op.VersaoEsperada < atual.Versao;
        atual.Atualizar(dto.Titulo, dto.DataHoraDisparo, dto.Canal, dto.Ativo, agora, seq);
        if (dto.Disparado && !atual.Disparado)
            atual.MarcarComoDisparado(agora, seq);

        return houveConflito ? ConflitoMesclado(op, atual.Versao, seq) : Aplicada(op, atual.Versao, seq);
    }

    private async Task<ResultadoOperacaoPushResponse> SincronizarAnexoAsync(
        Guid usuarioId, OperacaoPushRequest op, DateTimeOffset agora, CancellationToken ct)
    {
        if (op.TipoOperacao != TipoOperacaoSincronizacao.Excluir)
            throw new ExcecaoDeDominio("Envio de binarios de anexos deve usar o endpoint dedicado /api/v1/anexos.");

        var atual = await _contexto.Anexos
            .FirstOrDefaultAsync(a => a.UsuarioId == usuarioId && a.Id == op.EntidadeId, ct);
        var seq = await _contexto.ObterProximaSequenciaAsync(ct);

        if (atual is null)
            return Aplicada(op, 1, seq);

        atual.ExcluirLogicamente(agora, seq);
        return Aplicada(op, atual.Versao, seq);
    }

    private async Task<ResultadoOperacaoPushResponse> SincronizarPreferenciaAsync(
        Guid usuarioId, OperacaoPushRequest op, DateTimeOffset agora, CancellationToken ct)
    {
        var dto = DesserializarPayload<AtualizarPreferenciaVisualRequest>(op.Payload);
        var atual = await _contexto.PreferenciasVisuais
            .FirstOrDefaultAsync(p => p.UsuarioId == usuarioId, ct);
        var seq = await _contexto.ObterProximaSequenciaAsync(ct);

        if (atual is null)
        {
            atual = new PreferenciaVisual(usuarioId, agora, seq);
            atual.Atualizar(dto.Tema, dto.EstiloDeSuperficie, dto.PaletaId, dto.EfeitosReduzidos, agora, seq);
            await _contexto.PreferenciasVisuais.AddAsync(atual, ct);
            return Aplicada(op, atual.Versao, seq);
        }

        atual.Atualizar(dto.Tema, dto.EstiloDeSuperficie, dto.PaletaId, dto.EfeitosReduzidos, agora, seq);
        return Aplicada(op, atual.Versao, seq);
    }

    private async Task GarantirEspacoDoUsuarioAsync(Guid usuarioId, Guid espacoId, CancellationToken ct)
    {
        var existe = await _contexto.EspacosDeTrabalho.AsNoTracking()
            .AnyAsync(e => e.UsuarioId == usuarioId && e.Id == espacoId && !e.Excluido, ct);
        if (!existe)
            throw new ExcecaoNaoEncontrado("Espaco de trabalho nao encontrado ou excluido.");
    }

    private async Task<IReadOnlyList<Guid>> FiltrarEtiquetasValidasAsync(Guid usuarioId, IEnumerable<Guid> ids, CancellationToken ct)
    {
        var unicos = ids.Distinct().ToList();
        if (unicos.Count == 0)
            return [];

        return await _contexto.Etiquetas.AsNoTracking()
            .Where(e => e.UsuarioId == usuarioId && !e.Excluida && unicos.Contains(e.Id))
            .Select(e => e.Id)
            .ToListAsync(ct);
    }

    private async Task<long> ObterMaiorSequenciaDoUsuarioAsync(Guid usuarioId, CancellationToken ct)
    {
        var maximos = new[]
        {
            await _contexto.EspacosDeTrabalho.Where(x => x.UsuarioId == usuarioId).MaxAsync(x => (long?)x.SequenciaDeAlteracao, ct) ?? 0L,
            await _contexto.Quadros.Where(x => x.UsuarioId == usuarioId).MaxAsync(x => (long?)x.SequenciaDeAlteracao, ct) ?? 0L,
            await _contexto.Colunas.Where(x => x.UsuarioId == usuarioId).MaxAsync(x => (long?)x.SequenciaDeAlteracao, ct) ?? 0L,
            await _contexto.Etiquetas.Where(x => x.UsuarioId == usuarioId).MaxAsync(x => (long?)x.SequenciaDeAlteracao, ct) ?? 0L,
            await _contexto.Tarefas.Where(x => x.UsuarioId == usuarioId).MaxAsync(x => (long?)x.SequenciaDeAlteracao, ct) ?? 0L,
            await _contexto.Compromissos.Where(x => x.UsuarioId == usuarioId).MaxAsync(x => (long?)x.SequenciaDeAlteracao, ct) ?? 0L,
            await _contexto.Anotacoes.Where(x => x.UsuarioId == usuarioId).MaxAsync(x => (long?)x.SequenciaDeAlteracao, ct) ?? 0L,
            await _contexto.Lembretes.Where(x => x.UsuarioId == usuarioId).MaxAsync(x => (long?)x.SequenciaDeAlteracao, ct) ?? 0L,
            await _contexto.Anexos.Where(x => x.UsuarioId == usuarioId).MaxAsync(x => (long?)x.SequenciaDeAlteracao, ct) ?? 0L,
            await _contexto.PreferenciasVisuais.Where(x => x.UsuarioId == usuarioId).MaxAsync(x => (long?)x.SequenciaDeAlteracao, ct) ?? 0L
        };

        return maximos.Max();
    }

    private static T DesserializarPayload<T>(JsonElement? payload)
    {
        if (!payload.HasValue || payload.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined)
            throw new ExcecaoDeDominio("Payload da operacao de sincronizacao e obrigatorio.");

        var resultado = JsonSerializer.Deserialize<T>(payload.Value.GetRawText(), OpcoesJson);
        return resultado ?? throw new ExcecaoDeDominio("Payload da operacao de sincronizacao e invalido.");
    }

    private static ResultadoOperacaoPushResponse Aplicada(OperacaoPushRequest op, int versao, long sequencia) =>
        new(op.IdOperacao, op.TipoEntidade, op.EntidadeId, EstadoSincronizacaoOperacao.Aplicada, versao, sequencia, null, null);

    private static ResultadoOperacaoPushResponse ConflitoMesclado(OperacaoPushRequest op, int versao, long sequencia) =>
        new(op.IdOperacao, op.TipoEntidade, op.EntidadeId, EstadoSincronizacaoOperacao.ConflitoMesclado, versao, sequencia, null, "Alteracao mesclada com estado mais recente do servidor.");

    private static ResultadoOperacaoPushResponse RejeitadaExcluida(OperacaoPushRequest op) =>
        new(op.IdOperacao, op.TipoEntidade, op.EntidadeId, EstadoSincronizacaoOperacao.Rejeitada, null, null, null, "O registro ja foi excluido em outro dispositivo e nao pode ser reativado silenciosamente.");

    private sealed record PayloadEspacoSync(string Nome, string? Descricao, string? Cor, string? Icone);
    private sealed record PayloadQuadroSync(Guid EspacoDeTrabalhoId, string Nome, string? Descricao);
    private sealed record PayloadColunaSync(Guid QuadroId, string Nome, int Posicao, bool EhColunaDeConclusao);
    private sealed record PayloadEtiquetaSync(Guid EspacoDeTrabalhoId, string Nome, string? Cor);
    private sealed record PayloadTarefaSync(
        Guid EspacoDeTrabalhoId,
        string Titulo,
        string? Descricao,
        DateTimeOffset? DataDeInicio,
        DateTimeOffset? DataDePrazo,
        bool PrazoTemHorario,
        PrioridadeTarefa Prioridade,
        SituacaoTarefa Situacao,
        Guid? QuadroId,
        Guid? ColunaId,
        int Posicao,
        IReadOnlyList<Guid>? EtiquetasIds);
    private sealed record PayloadCompromissoSync(
        Guid EspacoDeTrabalhoId,
        string Titulo,
        string? Descricao,
        DateTimeOffset DataDeInicio,
        DateTimeOffset DataDeFim,
        bool DiaInteiro,
        string? Local);
    private sealed record PayloadAnotacaoSync(Guid EspacoDeTrabalhoId, string Titulo, string? Conteudo);
    private sealed record PayloadLembreteSync(
        Guid EspacoDeTrabalhoId,
        TipoAlvoLembrete TipoAlvo,
        Guid? AlvoId,
        string Titulo,
        DateTimeOffset DataHoraDisparo,
        CanalLembrete Canal,
        bool Ativo,
        bool Disparado);
}
