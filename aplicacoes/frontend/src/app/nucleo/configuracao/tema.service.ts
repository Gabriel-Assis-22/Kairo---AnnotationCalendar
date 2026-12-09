import { Injectable, signal } from '@angular/core';
import {
  EstiloDeSuperficie,
  PaletaId,
  PreferenciaVisual,
  TemaVisual
} from '../../compartilhado/modelos/modelos-dominio';

const PREFERENCIA_PADRAO: PreferenciaVisual = {
  id: 'local-padrao',
  tema: 'Sistema',
  estiloDeSuperficie: 'Padrao',
  paletaId: 'oceano',
  efeitosReduzidos: false,
  dataDeAtualizacao: new Date().toISOString(),
  versao: 1,
  sequenciaDeAlteracao: 0
};

@Injectable({ providedIn: 'root' })
export class TemaService {
  readonly preferencia = signal<PreferenciaVisual>(PREFERENCIA_PADRAO);
  readonly temaResolvidoEscuro = signal<boolean>(false);

  private _mediaQuery: MediaQueryList | null = null;

  constructor() {
    if (typeof window !== 'undefined' && typeof window.matchMedia === 'function') {
      this._mediaQuery = window.matchMedia('(prefers-color-scheme: dark)');
      this._mediaQuery.addEventListener('change', () => {
        if (this.preferencia().tema === 'Sistema') {
          this.aplicarNoDocumento(this.preferencia());
        }
      });
    }
    this.aplicarNoDocumento(PREFERENCIA_PADRAO);
  }

  aplicarPreferencia(pref: PreferenciaVisual): void {
    this.preferencia.set(pref);
    this.aplicarNoDocumento(pref);
  }

  private aplicarNoDocumento(pref: PreferenciaVisual): void {
    if (typeof document === 'undefined') return;

    const root = document.documentElement;
    const escuro = this.resolverModoEscuro(pref.tema);
    this.temaResolvidoEscuro.set(escuro);

    root.classList.toggle('tema-escuro', escuro);
    root.classList.toggle('estilo-glass', pref.estiloDeSuperficie === 'Glass');
    root.classList.toggle('efeitos-reduzidos', pref.efeitosReduzidos);
    root.setAttribute('data-paleta', pref.paletaId as PaletaId);
  }

  private resolverModoEscuro(tema: TemaVisual): boolean {
    if (tema === 'Escuro') return true;
    if (tema === 'Claro') return false;
    return this._mediaQuery?.matches ?? false;
  }

  ehGlassAtivo(): boolean {
    return this.preferencia().estiloDeSuperficie === ('Glass' as EstiloDeSuperficie);
  }
}
