import { Injectable, computed, inject, signal } from '@angular/core';
import {
  OperacaoDeSincronizacao,
  PullSincronizacaoResposta
} from '../../compartilhado/modelos/modelos-dominio';
import { agoraIso } from '../../compartilhado/utilitarios/utilitarios';
import { ApiRemotaService } from '../../dados/remoto/api-remota.service';
import {
  REPOSITORIO_ANEXOS,
  REPOSITORIO_ANOTACOES,
  REPOSITORIO_COMPROMISSOS,
  REPOSITORIO_ESPACOS,
  REPOSITORIO_ETIQUETAS,
  REPOSITORIO_FILA_SYNC,
  REPOSITORIO_LEMBRETES,
  REPOSITORIO_PREFERENCIAS,
  REPOSITORIO_QUADROS,
  REPOSITORIO_TAREFAS
} from '../../dados/repositorios/repositorios-contratos';
import { AutenticacaoService } from '../autenticacao/autenticacao.service';
import { ServicoDePlataforma } from '../plataforma/servico-de-plataforma';

const MAX_TENTATIVAS_AUTO = 5;
const TAMANHO_LOTE_PUSH = 50;

export type StatusVisualSync = 'Offline' | 'Sincronizando' | 'Pendente' | 'Erro' | 'Conflito' | 'Sincronizado';

@Injectable({ providedIn: 'root' })
export class SincronizacaoService {
  private readonly _api = inject(ApiRemotaService);
  private readonly _auth = inject(AutenticacaoService);
  private readonly _plataforma = inject(ServicoDePlataforma);
  private readonly _repoEspacos = inject(REPOSITORIO_ESPACOS);
  private readonly _repoQuadros = inject(REPOSITORIO_QUADROS);
  private readonly _repoEtiquetas = inject(REPOSITORIO_ETIQUETAS);
  private readonly _repoTarefas = inject(REPOSITORIO_TAREFAS);
  private readonly _repoCompromissos = inject(REPOSITORIO_COMPROMISSOS);
  private readonly _repoAnotacoes = inject(REPOSITORIO_ANOTACOES);
  private readonly _repoLembretes = inject(REPOSITORIO_LEMBRETES);
  private readonly _repoAnexos = inject(REPOSITORIO_ANEXOS);
  private readonly _repoPreferencias = inject(REPOSITORIO_PREFERENCIAS);
  private readonly _repoFila = inject(REPOSITORIO_FILA_SYNC);

  readonly sincronizando = signal<boolean>(false);
  readonly pendentes = signal<OperacaoDeSincronizacao[]>([]);
  readonly ultimaSincronizacaoEm = signal<string | null>(null);
  readonly mensagemStatus = signal<string | null>(null);
  readonly quantidadeConflitos = signal<number>(0);

  readonly statusVisual = computed<StatusVisualSync>(() => {
    if (!this._plataforma.estaOnline()) return 'Offline';
    if (this.sincronizando()) return 'Sincronizando';
    if (this.quantidadeConflitos() > 0) return 'Conflito';
    const ops = this.pendentes();
    if (ops.some((o) => o.estado === 'ComFalha' && o.tentativas >= MAX_TENTATIVAS_AUTO)) return 'Erro';
    if (ops.length > 0) return 'Pendente';
    return 'Sincronizado';
  });

  private _timerDebounce: ReturnType<typeof setTimeout> | null = null;
  private _timerRetry: ReturnType<typeof setTimeout> | null = null;
  private _timerPeriodico: ReturnType<typeof setInterval> | null = null;
  private _callbackAposPull: (() => Promise<void>) | null = null;

  registrarCallbackAposSincronizar(cb: () => Promise<void>): void {
    this._callbackAposPull = cb;
  }

  iniciarSincronizacaoPeriodica(intervaloMs = 10_000): void {
    this.pararSincronizacaoPeriodica();
    const intervaloSeguro = Math.max(5_000, intervaloMs);

    this._timerPeriodico = setInterval(() => {
      if (!this._auth.estaAutenticado() || this._auth.sessaoExpiradaRequerLogin()) return;
      if (!this._plataforma.estaOnline() || this.sincronizando()) return;
      if (typeof document !== 'undefined' && document.visibilityState !== 'visible') return;

      void this.sincronizarAgoraAsync(false, true);
    }, intervaloSeguro);
  }

  pararSincronizacaoPeriodica(): void {
    if (this._timerPeriodico) {
      clearInterval(this._timerPeriodico);
      this._timerPeriodico = null;
    }
    if (this._timerDebounce) {
      clearTimeout(this._timerDebounce);
      this._timerDebounce = null;
    }
    if (this._timerRetry) {
      clearTimeout(this._timerRetry);
      this._timerRetry = null;
    }
  }

  async atualizarContagemFilaAsync(): Promise<void> {
    const todas = await this._repoFila.listarTodas();
    const ativas = todas.filter((op) => op.estado !== 'Sincronizada');
    this.pendentes.set(ativas);
    this.quantidadeConflitos.set(ativas.filter((op) => op.estado === 'ComConflito').length);
  }

  async enfileirarOperacaoAsync(operacao: OperacaoDeSincronizacao): Promise<void> {
    await this._repoFila.salvar(operacao);
    await this.atualizarContagemFilaAsync();
    this.agendarSincronizacaoComDebounce();
  }

  agendarSincronizacaoComDebounce(atrasoMs = 1500): void {
    if (this._timerDebounce) clearTimeout(this._timerDebounce);
    if (!this._plataforma.estaOnline() || !this._auth.estaAutenticado()) return;

    this._timerDebounce = setTimeout(() => {
      void this.sincronizarAgoraAsync(false);
    }, atrasoMs);
  }

  async reenviarFalhasManualAsync(): Promise<void> {
    const todas = await this._repoFila.listarTodas();
    for (const op of todas) {
      if (op.estado === 'ComFalha' || op.estado === 'ComConflito') {
        op.estado = 'Pendente';
        op.tentativas = 0;
        op.proximaTentativaEm = null;
        op.ultimoErro = null;
        await this._repoFila.salvar(op);
      }
    }
    await this.atualizarContagemFilaAsync();
    await this.sincronizarAgoraAsync(true);
  }

  async sincronizarAgoraAsync(forcarManual = false, silencioso = false): Promise<void> {
    if (this.sincronizando()) return;
    if (!this._auth.estaAutenticado()) return;

    if (!this._plataforma.estaOnline()) {
      if (!silencioso) {
        this.mensagemStatus.set('Sem conexao. Alteracoes permanecem salvas localmente.');
      }
      await this.atualizarContagemFilaAsync();
      return;
    }

    if (!this._auth.obterAccessToken()) {
      const renovou = await this._auth.tentarRenovarSessaoAsync();
      if (!renovou) {
        this.mensagemStatus.set('Sessao expirada. Faca login novamente para sincronizar.');
        return;
      }
    }

    this.sincronizando.set(true);
    if (!silencioso) {
      this.mensagemStatus.set('Sincronizando dados...');
    }

    try {
      await this.enviarAnexosPendentesAsync();
      const enviouAlgo = await this.executarPushEmLotesAsync(forcarManual);
      const recebeuAlteracoes = await this.executarPullIncrementalAsync();

      this.ultimaSincronizacaoEm.set(agoraIso());
      if (this.quantidadeConflitos() === 0 && (!silencioso || enviouAlgo || recebeuAlteracoes)) {
        this.mensagemStatus.set('Sincronizado com sucesso.');
      }

      if (this._callbackAposPull && (!silencioso || enviouAlgo || recebeuAlteracoes)) {
        await this._callbackAposPull();
      }
    } catch (erro: unknown) {
      const mensagem = this.extrairMensagemErro(erro);
      this.mensagemStatus.set(`Falha ao sincronizar: ${mensagem}`);
      this.agendarRetryComBackoff();
    } finally {
      this.sincronizando.set(false);
      await this.atualizarContagemFilaAsync();
    }
  }

  private async enviarAnexosPendentesAsync(): Promise<void> {
    const anexos = await this._repoAnexos.listar();
    const pendentes = anexos.filter((a) => a.pendenteEnvio && !a.excluido);

    for (const anexo of pendentes) {
      const binario = await this._repoAnexos.obterBinario(anexo.id);
      if (!binario) continue;

      const bytes = Uint8Array.from(atob(binario.base64), (c) => c.charCodeAt(0));
      const blob = new Blob([bytes], { type: binario.tipoConteudo });
      const enviado = await this._api.enviarAnexoAsync(
        anexo.id,
        anexo.espacoDeTrabalhoId,
        anexo.tipoAlvo,
        anexo.alvoId,
        blob,
        binario.nomeOriginal
      );

      await this._repoAnexos.salvar({ ...enviado, pendenteEnvio: false });
      await this._repoAnexos.removerBinario(anexo.id);
    }
  }

  private async executarPushEmLotesAsync(forcarManual: boolean): Promise<boolean> {
    const dispositivoId = await this._plataforma.obterDispositivoIdAsync();
    const agoraMs = Date.now();
    const elegiveis = (await this._repoFila.listarPendentes()).filter((op) => {
      if (forcarManual) return true;
      if (op.tentativas >= MAX_TENTATIVAS_AUTO) return false;
      if (!op.proximaTentativaEm) return true;
      return new Date(op.proximaTentativaEm).getTime() <= agoraMs;
    });

    if (elegiveis.length === 0) return false;

    for (let i = 0; i < elegiveis.length; i += TAMANHO_LOTE_PUSH) {
      const lote = elegiveis.slice(i, i + TAMANHO_LOTE_PUSH);

      for (const op of lote) {
        op.estado = 'Sincronizando';
        await this._repoFila.salvar(op);
      }

      try {
        const resposta = await this._api.pushSincronizacaoAsync(dispositivoId, lote);

        for (const res of resposta.resultados) {
          const original = lote.find((x) => x.idOperacao === res.idOperacao);
          if (!original) continue;

          if (res.estado === 'Aplicada' || res.estado === 'JaProcessada' || res.estado === 'ConflitoMesclado') {
            await this._repoFila.remover(original.idOperacao);
          } else if (res.estado === 'ConflitoCopiaCriada') {
            this.mensagemStatus.set(
              res.mensagem ?? 'Conflito em anotacao: uma copia de seguranca foi preservada.'
            );
            await this._repoFila.remover(original.idOperacao);
          } else {
            original.estado = 'ComConflito';
            original.ultimoErro = res.mensagem ?? 'Operacao rejeitada pelo servidor.';
            this.mensagemStatus.set(original.ultimoErro);
            await this._repoFila.salvar(original);
          }
        }
      } catch (erro: unknown) {
        const mensagem = this.extrairMensagemErro(erro);
        for (const op of lote) {
          op.tentativas += 1;
          op.estado = 'ComFalha';
          op.ultimoErro = mensagem;
          op.proximaTentativaEm = this.calcularProximaTentativaIso(op.tentativas);
          await this._repoFila.salvar(op);
        }
        throw erro;
      }
    }
    return true;
  }

  private async executarPullIncrementalAsync(): Promise<boolean> {
    const cursorInicial = await this._plataforma.obterCursorSincronizacaoAsync();
    let cursor = cursorInicial;
    let temMais = true;
    let guardLoop = 0;

    while (temMais && guardLoop < 20) {
      guardLoop++;
      const dados = await this._api.pullSincronizacaoAsync(cursor, 100);
      await this.mesclarPullNoBancoLocalAsync(dados);

      cursor = dados.novoCursor;
      await this._plataforma.salvarCursorSincronizacaoAsync(cursor);
      temMais = dados.temMais;
    }

    return cursor > cursorInicial;
  }

  private async mesclarPullNoBancoLocalAsync(dados: PullSincronizacaoResposta): Promise<void> {
    if (dados.espacosDeTrabalho.length > 0) await this._repoEspacos.salvarLote(dados.espacosDeTrabalho);
    if (dados.quadros.length > 0) await this._repoQuadros.salvarQuadrosLote(dados.quadros);
    if (dados.colunas.length > 0) await this._repoQuadros.salvarColunasLote(dados.colunas);
    if (dados.etiquetas.length > 0) await this._repoEtiquetas.salvarLote(dados.etiquetas);
    if (dados.tarefas.length > 0) await this._repoTarefas.salvarLote(dados.tarefas);
    if (dados.compromissos.length > 0) await this._repoCompromissos.salvarLote(dados.compromissos);
    if (dados.anotacoes.length > 0) await this._repoAnotacoes.salvarLote(dados.anotacoes);
    if (dados.lembretes.length > 0) await this._repoLembretes.salvarLote(dados.lembretes);
    if (dados.anexos.length > 0) {
      await this._repoAnexos.salvarLote(dados.anexos.map((a) => ({ ...a, pendenteEnvio: false })));
    }
    if (dados.preferenciaVisual) {
      await this._repoPreferencias.salvar(dados.preferenciaVisual);
    }
  }

  private calcularProximaTentativaIso(tentativas: number): string {
    const atrasosSegundos = [5, 15, 45, 120, 300];
    const base = atrasosSegundos[Math.min(tentativas - 1, atrasosSegundos.length - 1)] * 1000;
    const jitter = Math.floor(Math.random() * 2000);
    return new Date(Date.now() + base + jitter).toISOString();
  }

  private agendarRetryComBackoff(): void {
    if (this._timerRetry) clearTimeout(this._timerRetry);
    if (!this._plataforma.estaOnline()) return;

    this._timerRetry = setTimeout(() => {
      void this.sincronizarAgoraAsync(false);
    }, 15_000);
  }

  private extrairMensagemErro(erro: unknown): string {
    const err = erro as { error?: { detail?: string; title?: string }; message?: string; status?: number };
    if (err?.status === 0) return 'Servidor indisponivel ou acordando (cold start).';
    return err?.error?.detail ?? err?.error?.title ?? err?.message ?? 'Erro de comunicacao.';
  }
}
