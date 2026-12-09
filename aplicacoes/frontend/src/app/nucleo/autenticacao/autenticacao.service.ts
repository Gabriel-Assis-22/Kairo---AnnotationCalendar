import { Injectable, computed, inject, signal } from '@angular/core';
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

  readonly usuario = signal<UsuarioResumo | null>(null);
  readonly inicializado = signal<boolean>(false);
  readonly sessaoExpiradaRequerLogin = signal<boolean>(false);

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
      this.usuario.set(sessaoLocal.usuario);
    }

    if (this._plataforma.estaOnline()) {
      const renovou = await this.tentarRenovarSessaoAsync();
      if (!renovou && sessaoLocal) {
        // Mantem acesso leitura/edicao offline apenas se houver erro de rede;
        // se o servidor respondeu 401 explicito, sessaoExpiradaRequerLogin ja foi marcado.
      }
    }

    this.inicializado.set(true);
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

  async logoutAsync(): Promise<void> {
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

    await this._plataforma.removerRefreshTokenSeguroAsync();
    await this._plataforma.salvarCursorSincronizacaoAsync(0);
    await this._plataforma.salvarEspacoAtivoIdAsync(null);
    await this._repoSessao.limparBancoCompleto();
  }

  async solicitarRecuperacaoSenhaAsync(email: string): Promise<string> {
    const resposta = await this._api.solicitarRecuperacaoSenhaAsync(email);
    return resposta.mensagem;
  }

  private async aplicarSessaoAutenticadaAsync(resposta: AutenticacaoResposta): Promise<void> {
    const sessaoAnterior = await this._repoSessao.obter();

    // Protecao obrigatoria de isolamento: ao trocar de conta no mesmo aparelho, limpa todo o banco local.
    if (sessaoAnterior && sessaoAnterior.usuario.id !== resposta.usuario.id) {
      await this._repoSessao.limparBancoCompleto();
      await this._plataforma.salvarCursorSincronizacaoAsync(0);
      await this._plataforma.salvarEspacoAtivoIdAsync(null);
    }

    this._accessToken = resposta.accessToken;
    this._accessTokenExpiraEmMs = new Date(resposta.accessTokenExpiraEm).getTime();

    if (this._plataforma.ehNativo && resposta.refreshToken) {
      await this._plataforma.salvarRefreshTokenSeguroAsync(resposta.refreshToken);
    }

    const novaSessao: SessaoLocal = {
      id: 'ativa',
      usuario: resposta.usuario,
      ultimaAutenticacaoEm: agoraIso()
    };

    await this._repoSessao.salvar(novaSessao);
    this.usuario.set(resposta.usuario);
    this.sessaoExpiradaRequerLogin.set(false);
  }
}
