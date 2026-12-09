import { Injectable, computed, inject, signal } from '@angular/core';
import { environment } from '../../../environments/environment';
import {
  AutenticacaoResposta,
  SessaoLocal,
  UsuarioResumo
} from '../../compartilhado/modelos/modelos-dominio';
import { agoraIso } from '../../compartilhado/utilitarios/utilitarios';
import { ApiRemotaService } from '../../dados/remoto/api-remota.service';
import {
  REPOSITORIO_FILA_SYNC,
  REPOSITORIO_SESSAO_LOCAL
} from '../../dados/repositorios/repositorios-contratos';
import { ServicoDePlataforma } from '../plataforma/servico-de-plataforma';

@Injectable({ providedIn: 'root' })
export class AutenticacaoService {
  private readonly _api = inject(ApiRemotaService);
  private readonly _plataforma = inject(ServicoDePlataforma);
  private readonly _repoSessao = inject(REPOSITORIO_SESSAO_LOCAL);
  private readonly _repoFila = inject(REPOSITORIO_FILA_SYNC);

  // Access token mantido EXCLUSIVAMENTE em memoria (nunca em localStorage).
  private _accessToken: string | null = null;
  private _accessTokenExpiraEmMs = 0;
  private _renovacaoEmAndamento: Promise<boolean> | null = null;

  private _ultimaAtividadeMs = Date.now();
  private _ultimoSalvamentoAtividadeMs = 0;
  private _timerInatividade: ReturnType<typeof setInterval> | null = null;
  private _listenerAtividade: (() => void) | null = null;
  private _callbackExpiracaoInatividade: (() => void) | null = null;

  readonly usuario = signal<UsuarioResumo | null>(null);
  readonly inicializado = signal<boolean>(false);
  readonly sessaoExpiradaRequerLogin = signal<boolean>(false);
  readonly motivoDesconexao = signal<string | null>(null);

  readonly estaAutenticado = computed(() => this.usuario() !== null);

  obterAccessToken(): string | null {
    if (!this._accessToken) return null;
    if (Date.now() >= this._accessTokenExpiraEmMs - 15_000) return null;
    return this._accessToken;
  }

  async inicializarSessaoAsync(): Promise<void> {
    if (this.inicializado()) return;

    await this._plataforma.inicializarAsync();
    const sessaoLocal = await this._repoSessao.obter();

    if (sessaoLocal) {
      const referenciaAtividade = sessaoLocal.ultimaAtividadeEm ?? sessaoLocal.ultimaAutenticacaoEm;
      const inativoMs = Date.now() - new Date(referenciaAtividade).getTime();
      const limiteMs = environment.timeoutSessaoInativaMinutos * 60_000;

      // Se excedeu o timeout de inatividade mesmo com o app fechado, exige novo login
      // preservando integralmente o banco local e a fila de sincronizacao.
      if (inativoMs > limiteMs) {
        await this.encerrarPorInatividadeAsync();
        this.inicializado.set(true);
        return;
      }

      this._ultimaAtividadeMs = Date.now();
      this.usuario.set(sessaoLocal.usuario);
    }

    if (this._plataforma.estaOnline() && this.usuario()) {
      await this.tentarRenovarSessaoAsync();
    }

    this.inicializado.set(true);
  }

  iniciarMonitorDeInatividade(aoExpirar: () => void): void {
    this.pararMonitorDeInatividade();
    this._callbackExpiracaoInatividade = aoExpirar;
    this._ultimaAtividadeMs = Date.now();

    const registrarAtividade = () => {
      const agora = Date.now();
      this._ultimaAtividadeMs = agora;

      // Persiste ultima atividade a cada 30s para suportar fechamento/reabertura do app
      if (agora - this._ultimoSalvamentoAtividadeMs >= 30_000) {
        this._ultimoSalvamentoAtividadeMs = agora;
        void this.persistirUltimaAtividadeAsync();
      }
    };

    this._listenerAtividade = registrarAtividade;
    if (typeof window !== 'undefined') {
      window.addEventListener('pointerdown', registrarAtividade, { passive: true });
      window.addEventListener('keydown', registrarAtividade, { passive: true });
      window.addEventListener('touchstart', registrarAtividade, { passive: true });
    }

    const limiteMs = environment.timeoutSessaoInativaMinutos * 60_000;
    this._timerInatividade = setInterval(() => {
      if (!this.estaAutenticado()) return;
      if (Date.now() - this._ultimaAtividadeMs >= limiteMs) {
        void this.encerrarPorInatividadeAsync();
      }
    }, 15_000);
  }

  pararMonitorDeInatividade(): void {
    if (this._timerInatividade) {
      clearInterval(this._timerInatividade);
      this._timerInatividade = null;
    }

    if (this._listenerAtividade && typeof window !== 'undefined') {
      window.removeEventListener('pointerdown', this._listenerAtividade);
      window.removeEventListener('keydown', this._listenerAtividade);
      window.removeEventListener('touchstart', this._listenerAtividade);
      this._listenerAtividade = null;
    }

    this._callbackExpiracaoInatividade = null;
  }

  async registrarAsync(nome: string, email: string, senha: string): Promise<UsuarioResumo> {
    await this._plataforma.inicializarAsync();
    const dispositivoId = await this._plataforma.obterDispositivoIdAsync();
    const fusoHorario = Intl.DateTimeFormat().resolvedOptions().timeZone || 'America/Sao_Paulo';

    const resposta = await this._api.registrarAsync({
      nome,
      email,
      senha,
      fusoHorario,
      dispositivoId
    });

    await this.aplicarSessaoAutenticadaAsync(resposta);
    return resposta.usuario;
  }

  async loginAsync(email: string, senha: string): Promise<UsuarioResumo> {
    await this._plataforma.inicializarAsync();
    const dispositivoId = await this._plataforma.obterDispositivoIdAsync();

    const resposta = await this._api.loginAsync({
      email,
      senha,
      dispositivoId
    });

    await this.aplicarSessaoAutenticadaAsync(resposta);
    return resposta.usuario;
  }

  async tentarRenovarSessaoAsync(): Promise<boolean> {
    if (this._renovacaoEmAndamento) return this._renovacaoEmAndamento;

    this._renovacaoEmAndamento = (async () => {
      try {
        const dispositivoId = await this._plataforma.obterDispositivoIdAsync();
        const refreshSeguro = this._plataforma.ehNativo
          ? await this._plataforma.obterRefreshTokenSeguroAsync()
          : null;

        if (this._plataforma.ehNativo && !refreshSeguro) {
          return false;
        }

        const resposta = await this._api.renovarTokenAsync({
          refreshToken: refreshSeguro,
          dispositivoId
        });

        await this.aplicarSessaoAutenticadaAsync(resposta);
        this.sessaoExpiradaRequerLogin.set(false);
        return true;
      } catch (erro: unknown) {
        const status = (erro as { status?: number })?.status;
        if (status === 401 || status === 403) {
          this._accessToken = null;
          this._accessTokenExpiraEmMs = 0;
          await this._plataforma.removerRefreshTokenSeguroAsync();
          if (this.usuario() !== null) {
            this.sessaoExpiradaRequerLogin.set(true);
          }
        }
        return false;
      } finally {
        this._renovacaoEmAndamento = null;
      }
    })();

    return this._renovacaoEmAndamento;
  }

  async contarPendenciasAntesDeSairAsync(): Promise<number> {
    const pendentes = await this._repoFila.listarPendentes();
    return pendentes.length;
  }

  // Expiracao automatica por inatividade: encerra credenciais ativas e exige novo login,
  // MAS preserva 100% dos dados locais e da fila de sincronizacao para zero perda de dados.
  async encerrarPorInatividadeAsync(): Promise<void> {
    const callback = this._callbackExpiracaoInatividade;
    this.pararMonitorDeInatividade();

    const refreshSeguro = this._plataforma.ehNativo
      ? await this._plataforma.obterRefreshTokenSeguroAsync()
      : null;

    if (this._plataforma.estaOnline() && this._accessToken) {
      try {
        await this._api.logoutAsync(refreshSeguro);
      } catch {
        // Sem impacto: credenciais locais ja serao removidas abaixo
      }
    }

    this._accessToken = null;
    this._accessTokenExpiraEmMs = 0;
    this.usuario.set(null);
    this.sessaoExpiradaRequerLogin.set(false);
    this.motivoDesconexao.set(
      `Sessao encerrada automaticamente apos ${environment.timeoutSessaoInativaMinutos} minutos de inatividade. Seus dados locais e alteracoes pendentes foram preservados — faca login novamente para continuar.`
    );

    await this._plataforma.removerRefreshTokenSeguroAsync();

    if (callback) {
      callback();
    }
  }

  async logoutAsync(): Promise<void> {
    this.pararMonitorDeInatividade();

    const refreshSeguro = this._plataforma.ehNativo
      ? await this._plataforma.obterRefreshTokenSeguroAsync()
      : null;

    if (this._plataforma.estaOnline() && this._accessToken) {
      try {
        await this._api.logoutAsync(refreshSeguro);
      } catch {
        // Garante limpeza local mesmo em falha de rede durante logout
      }
    }

    this._accessToken = null;
    this._accessTokenExpiraEmMs = 0;
    this.usuario.set(null);
    this.sessaoExpiradaRequerLogin.set(false);
    this.motivoDesconexao.set(null);

    await this._plataforma.removerRefreshTokenSeguroAsync();
    await this._plataforma.salvarCursorSincronizacaoAsync(0);
    await this._plataforma.salvarEspacoAtivoIdAsync(null);
    await this._repoSessao.limparBancoCompleto();
  }

  async solicitarRecuperacaoSenhaAsync(email: string): Promise<string> {
    const resposta = await this._api.solicitarRecuperacaoSenhaAsync(email);
    return resposta.mensagem;
  }

  private async persistirUltimaAtividadeAsync(): Promise<void> {
    const atual = await this._repoSessao.obter();
    if (!atual) return;
    await this._repoSessao.salvar({
      ...atual,
      ultimaAtividadeEm: agoraIso()
    });
  }

  private async aplicarSessaoAutenticadaAsync(resposta: AutenticacaoResposta): Promise<void> {
    const sessaoAnterior = await this._repoSessao.obter();

    // Protecao obrigatoria de isolamento: ao trocar de conta no mesmo aparelho, limpa todo o banco local.
    // Se for o mesmo usuario voltando apos expiracao por inatividade, preserva 100% dos dados e pendencias.
    if (sessaoAnterior && sessaoAnterior.usuario.id !== resposta.usuario.id) {
      await this._repoSessao.limparBancoCompleto();
      await this._plataforma.salvarCursorSincronizacaoAsync(0);
      await this._plataforma.salvarEspacoAtivoIdAsync(null);
    }

    this._accessToken = resposta.accessToken;
    this._accessTokenExpiraEmMs = new Date(resposta.accessTokenExpiraEm).getTime();
    this._ultimaAtividadeMs = Date.now();
    this._ultimoSalvamentoAtividadeMs = this._ultimaAtividadeMs;

    if (this._plataforma.ehNativo && resposta.refreshToken) {
      await this._plataforma.salvarRefreshTokenSeguroAsync(resposta.refreshToken);
    }

    const agora = agoraIso();
    const novaSessao: SessaoLocal = {
      id: 'ativa',
      usuario: resposta.usuario,
      ultimaAutenticacaoEm: agora,
      ultimaAtividadeEm: agora
    };

    await this._repoSessao.salvar(novaSessao);
    this.usuario.set(resposta.usuario);
    this.sessaoExpiradaRequerLogin.set(false);
    this.motivoDesconexao.set(null);
  }
}
