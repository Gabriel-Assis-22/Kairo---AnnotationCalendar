import { Injectable, signal } from '@angular/core';
import { Capacitor } from '@capacitor/core';
import { App } from '@capacitor/app';
import { Network } from '@capacitor/network';
import { Preferences } from '@capacitor/preferences';
import { LocalNotifications } from '@capacitor/local-notifications';
import { SecureStorage } from '@aparajita/capacitor-secure-storage';
import { gerarUuid } from '../../compartilhado/utilitarios/utilitarios';
import { Lembrete } from '../../compartilhado/modelos/modelos-dominio';

const CHAVE_DISPOSITIVO = 'kairo_dispositivo_id';
const CHAVE_REFRESH_SEGURO = 'kairo_refresh_token_seguro';
const CHAVE_CURSOR_SYNC = 'kairo_cursor_sync';
const CHAVE_ESPACO_ATIVO = 'kairo_espaco_ativo';

@Injectable({ providedIn: 'root' })
export class ServicoDePlataforma {
  readonly ehNativo = Capacitor.isNativePlatform();
  readonly ehAndroid = Capacitor.getPlatform() === 'android';
  readonly estaOnline = signal<boolean>(typeof navigator !== 'undefined' ? navigator.onLine : true);

  private _dispositivoId: string | null = null;
  private readonly _callbacksRetornoPrimeiroPlano: Array<() => void> = [];
  private readonly _callbacksReconexao: Array<() => void> = [];
  private _inicializado = false;

  async inicializarAsync(): Promise<void> {
    if (this._inicializado) return;
    this._inicializado = true;

    await this.obterDispositivoIdAsync();

    try {
      const status = await Network.getStatus();
      this.estaOnline.set(status.connected);

      await Network.addListener('networkStatusChange', (novoStatus) => {
        const estavaOffline = !this.estaOnline();
        this.estaOnline.set(novoStatus.connected);
        if (estavaOffline && novoStatus.connected) {
          this._callbacksReconexao.forEach((cb) => cb());
        }
      });
    } catch {
      if (typeof window !== 'undefined') {
        window.addEventListener('online', () => {
          this.estaOnline.set(true);
          this._callbacksReconexao.forEach((cb) => cb());
        });
        window.addEventListener('offline', () => this.estaOnline.set(false));
      }
    }

    if (this.ehNativo) {
      await App.addListener('appStateChange', ({ isActive }) => {
        if (isActive) {
          this._callbacksRetornoPrimeiroPlano.forEach((cb) => cb());
        }
      });
    } else if (typeof document !== 'undefined') {
      document.addEventListener('visibilitychange', () => {
        if (document.visibilityState === 'visible') {
          this._callbacksRetornoPrimeiroPlano.forEach((cb) => cb());
        }
      });
    }
  }

  aoReconectar(callback: () => void): void {
    this._callbacksReconexao.push(callback);
  }

  aoVoltarPrimeiroPlano(callback: () => void): void {
    this._callbacksRetornoPrimeiroPlano.push(callback);
  }

  async obterDispositivoIdAsync(): Promise<string> {
    if (this._dispositivoId) return this._dispositivoId;
    const salvo = await Preferences.get({ key: CHAVE_DISPOSITIVO });
    if (salvo.value) {
      this._dispositivoId = salvo.value;
      return salvo.value;
    }

    const prefixo = this.ehAndroid ? 'android' : 'web';
    const novoId = `${prefixo}-${gerarUuid()}`;
    await Preferences.set({ key: CHAVE_DISPOSITIVO, value: novoId });
    this._dispositivoId = novoId;
    return novoId;
  }

  async salvarRefreshTokenSeguroAsync(token: string): Promise<void> {
    if (!this.ehNativo) return;
    await SecureStorage.set(CHAVE_REFRESH_SEGURO, token);
  }

  async obterRefreshTokenSeguroAsync(): Promise<string | null> {
    if (!this.ehNativo) return null;
    try {
      const valor = await SecureStorage.get(CHAVE_REFRESH_SEGURO);
      return typeof valor === 'string' && valor.length > 0 ? valor : null;
    } catch {
      return null;
    }
  }

  async removerRefreshTokenSeguroAsync(): Promise<void> {
    if (!this.ehNativo) return;
    try {
      await SecureStorage.remove(CHAVE_REFRESH_SEGURO);
    } catch {
      // Ignora caso nao exista token salvo
    }
  }

  async obterCursorSincronizacaoAsync(): Promise<number> {
    const salvo = await Preferences.get({ key: CHAVE_CURSOR_SYNC });
    const parsed = salvo.value ? Number(salvo.value) : 0;
    return Number.isFinite(parsed) && parsed >= 0 ? parsed : 0;
  }

  async salvarCursorSincronizacaoAsync(cursor: number): Promise<void> {
    await Preferences.set({ key: CHAVE_CURSOR_SYNC, value: String(cursor) });
  }

  async obterEspacoAtivoIdAsync(): Promise<string | null> {
    const salvo = await Preferences.get({ key: CHAVE_ESPACO_ATIVO });
    return salvo.value || null;
  }

  async salvarEspacoAtivoIdAsync(espacoId: string | null): Promise<void> {
    if (!espacoId) {
      await Preferences.remove({ key: CHAVE_ESPACO_ATIVO });
      return;
    }
    await Preferences.set({ key: CHAVE_ESPACO_ATIVO, value: espacoId });
  }

  async agendarNotificacaoLembreteAsync(lembrete: Lembrete): Promise<void> {
    const dataDisparo = new Date(lembrete.dataHoraDisparo);
    if (!lembrete.ativo || lembrete.excluido || lembrete.disparado || dataDisparo.getTime() <= Date.now()) {
      return;
    }

    if (this.ehNativo) {
      try {
        const permissao = await LocalNotifications.checkPermissions();
        if (permissao.display !== 'granted') {
          const solicitada = await LocalNotifications.requestPermissions();
          if (solicitada.display !== 'granted') return;
        }

        const idNumerico = this.gerarIdNotificacaoNumerico(lembrete.id);
        await LocalNotifications.schedule({
          notifications: [
            {
              id: idNumerico,
              title: 'Lembrete Kairo',
              body: lembrete.titulo,
              schedule: { at: dataDisparo, allowWhileIdle: true },
              extra: { lembreteId: lembrete.id, alvoId: lembrete.alvoId }
            }
          ]
        });
      } catch {
        // Fallback silencioso: lembretes continuam visiveis no app
      }
    }
  }

  async cancelarNotificacaoLembreteAsync(lembreteId: string): Promise<void> {
    if (!this.ehNativo) return;
    try {
      const idNumerico = this.gerarIdNotificacaoNumerico(lembreteId);
      await LocalNotifications.cancel({ notifications: [{ id: idNumerico }] });
    } catch {
      // Sem acao se nao houver notificacao agendada
    }
  }

  private gerarIdNotificacaoNumerico(uuid: string): number {
    let hash = 0;
    for (let i = 0; i < uuid.length; i++) {
      hash = (hash * 31 + uuid.charCodeAt(i)) | 0;
    }
    return Math.abs(hash) % 2147483000 || 1;
  }
}
