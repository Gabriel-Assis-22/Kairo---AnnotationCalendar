import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';
import { environment } from '../../../environments/environment';
import {
  EstiloDeSuperficie,
  PALETAS_DISPONIVEIS,
  PaletaId,
  TemaVisual
} from '../../compartilhado/modelos/modelos-dominio';
import { formatarDataHora } from '../../compartilhado/utilitarios/utilitarios';
import { AutenticacaoService } from '../../nucleo/autenticacao/autenticacao.service';
import { EstadoKairoService } from '../../nucleo/configuracao/estado-kairo.service';
import { TemaService } from '../../nucleo/configuracao/tema.service';
import { ServicoDePlataforma } from '../../nucleo/plataforma/servico-de-plataforma';
import { SincronizacaoService } from '../../nucleo/sincronizacao/sincronizacao.service';

@Component({
  selector: 'kairo-preferencias-page',
  standalone: true,
  imports: [CommonModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="kairo-pagina">
      <div class="kairo-cabecalho-pagina">
        <div>
          <h1>Preferencias e Sincronizacao</h1>
          <p class="kairo-texto-suave">Personalize tema, paleta global, Tema Glass e acompanhe sua fila offline.</p>
        </div>
      </div>

      <div class="grade-preferencias">
        <!-- Aparencia -->
        <section class="kairo-card" aria-labelledby="sec-aparencia">
          <h2 id="sec-aparencia">Aparencia e Tema</h2>

          <div class="bloco-opcao">
            <strong>Modo de cor</strong>
            <div class="grupo-botoes">
              @for (opcao of opcoesTema; track opcao.valor) {
                <button
                  type="button"
                  class="kairo-btn kairo-btn-compacto"
                  [class.kairo-btn-primario]="tema.preferencia().tema === opcao.valor"
                  (click)="definirTema(opcao.valor)"
                >
                  {{ opcao.rotulo }}
                </button>
              }
            </div>
          </div>

          <div class="bloco-opcao">
            <strong>Estilo de superficie (Tema Glass)</strong>
            <p class="kairo-texto-suave">
              Aplica vidro fosco sutil apenas em paineis estruturais, com fallback automatico quando nao suportado.
            </p>
            <div class="grupo-botoes">
              <button
                type="button"
                class="kairo-btn kairo-btn-compacto"
                [class.kairo-btn-primario]="tema.preferencia().estiloDeSuperficie === 'Padrao'"
                (click)="definirSuperficie('Padrao')"
              >
                Padrao solido
              </button>
              <button
                type="button"
                class="kairo-btn kairo-btn-compacto"
                [class.kairo-btn-primario]="tema.preferencia().estiloDeSuperficie === 'Glass'"
                (click)="definirSuperficie('Glass')"
              >
                Tema Glass
              </button>
            </div>
          </div>

          <div class="bloco-opcao">
            <label class="checkbox-linha">
              <input
                type="checkbox"
                [checked]="tema.preferencia().efeitosReduzidos"
                (change)="alternarEfeitosReduzidos($event)"
              />
              <span><strong>Efeitos reduzidos</strong> (desativa desfoque para maximo desempenho no Android)</span>
            </label>
          </div>

          <div class="bloco-opcao">
            <strong>Paleta visual global (regra 60-30-10)</strong>
            <div class="grade-paletas">
              @for (paleta of paletas; track paleta.id) {
                <button
                  type="button"
                  class="card-paleta"
                  [class.ativa]="tema.preferencia().paletaId === paleta.id"
                  (click)="definirPaleta(paleta.id)"
                >
                  <div class="amostras">
                    <span [style.background]="paleta.corPrincipal" title="60% Base"></span>
                    <span [style.background]="paleta.corSecundaria" title="30% Secundaria"></span>
                    <span [style.background]="paleta.corDestaque" title="10% Destaque"></span>
                  </div>
                  <strong>{{ paleta.nome }}</strong>
                  <small class="kairo-texto-suave">{{ paleta.descricao }}</small>
                </button>
              }
            </div>
          </div>
        </section>

        <!-- Diagnostico de Sincronizacao e Conta -->
        <section class="kairo-card" aria-labelledby="sec-sync">
          <h2 id="sec-sync">Sincronizacao Offline-First</h2>

          <dl class="lista-status">
            <div>
              <dt>Conexao atual</dt>
              <dd>{{ plataforma.estaOnline() ? 'Online' : 'Offline' }}</dd>
            </div>
            <div>
              <dt>Estado</dt>
              <dd>{{ sync.statusVisual() }}</dd>
            </div>
            <div>
              <dt>Operacoes na fila</dt>
              <dd>{{ sync.pendentes().length }}</dd>
            </div>
            <div>
              <dt>Ultima sincronizacao</dt>
              <dd>{{ sync.ultimaSincronizacaoEm() ? formatarDataHora(sync.ultimaSincronizacaoEm()) : 'Ainda nao sincronizado' }}</dd>
            </div>
            <div>
              <dt>Sync automatico</dt>
              <dd>A cada {{ intervaloSyncSegundos }}s</dd>
            </div>
            <div>
              <dt>Expiracao por inatividade</dt>
              <dd>{{ timeoutSessaoMinutos }} min (preserva dados locais)</dd>
            </div>
          </dl>

          @if (sync.mensagemStatus()) {
            <div class="kairo-alerta kairo-alerta-info">{{ sync.mensagemStatus() }}</div>
          }

          <div class="grupo-botoes">
            <button
              type="button"
              class="kairo-btn kairo-btn-primario"
              [disabled]="sync.sincronizando()"
              (click)="sincronizarAgora()"
            >
              {{ sync.sincronizando() ? 'Sincronizando...' : 'Sincronizar agora' }}
            </button>
            @if (sync.pendentes().length > 0) {
              <button type="button" class="kairo-btn" (click)="reenviarFalhas()">Reenviar fila pendente</button>
            }
          </div>

          @if (sync.pendentes().length > 0) {
            <ul class="lista-fila">
              @for (op of sync.pendentes(); track op.idOperacao) {
                <li class="item-fila">
                  <strong>{{ op.tipoOperacao }} {{ op.tipoEntidade }}</strong>
                  <span class="kairo-badge kairo-badge-alerta">{{ op.estado }} ({{ op.tentativas }}x)</span>
                  @if (op.ultimoErro) {
                    <small class="erro-fila">{{ op.ultimoErro }}</small>
                  }
                </li>
              }
            </ul>
          }

          <div class="bloco-conta">
            <h3>Conta conectada</h3>
            <p class="kairo-texto-suave">
              {{ auth.usuario()?.nome }} ({{ auth.usuario()?.email }})
            </p>
            <button type="button" class="kairo-btn kairo-btn-perigo" (click)="abrirConfirmacaoLogout()">Encerrar sessao</button>
          </div>
        </section>
      </div>
    </div>

    @if (exibirModalLogout()) {
      <div class="kairo-modal-backdrop" role="dialog" aria-modal="true" aria-labelledby="pref-titulo-logout">
        <div class="kairo-modal-painel superficie-regional">
          <h2 id="pref-titulo-logout">Encerrar sessao?</h2>
          @if (pendenciasLogout() > 0) {
            <div class="kairo-alerta kairo-alerta-erro">
              Voce possui {{ pendenciasLogout() }} alteracao(oes) local(is) ainda nao sincronizadas.
              Ao encerrar manualmente, os dados locais serao removidos deste dispositivo.
            </div>
          } @else {
            <p class="kairo-texto-suave">Os dados locais serao removidos deste dispositivo ao sair.</p>
          }
          <div class="acoes-modal">
            <button type="button" class="kairo-btn" (click)="exibirModalLogout.set(false)">Cancelar</button>
            <button type="button" class="kairo-btn kairo-btn-perigo" (click)="sair()">Confirmar saida</button>
          </div>
        </div>
      </div>
    }
  `,
  styles: `
    .grade-preferencias {
      display: grid;
      grid-template-columns: 1fr;
      gap: var(--espaco-4);
    }
    .grade-preferencias h2 {
      margin: 0 0 var(--espaco-4);
      font-size: 1.15rem;
    }
    .bloco-opcao {
      margin-bottom: var(--espaco-5);
    }
    .grupo-botoes {
      display: flex;
      flex-wrap: wrap;
      gap: var(--espaco-2);
      margin-top: var(--espaco-2);
    }
    .checkbox-linha {
      display: flex;
      align-items: center;
      gap: var(--espaco-2);
      cursor: pointer;
    }
    .grade-paletas {
      display: grid;
      grid-template-columns: 1fr;
      gap: var(--espaco-2);
      margin-top: var(--espaco-2);
    }
    .card-paleta {
      text-align: left;
      padding: var(--espaco-3);
      border-radius: var(--raio-sm);
      border: 2px solid var(--cor-borda);
      background: var(--cor-superficie-elevada);
      color: var(--cor-texto-principal);
      cursor: pointer;
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
    }
    .card-paleta.ativa {
      border-color: var(--cor-destaque);
    }
    .amostras {
      display: flex;
      gap: 0.35rem;
      margin-bottom: 0.25rem;
    }
    .amostras span {
      width: 24px;
      height: 16px;
      border-radius: 4px;
      border: 1px solid var(--cor-borda);
    }
    .lista-status {
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: var(--espaco-3);
      margin: 0 0 var(--espaco-4);
    }
    .lista-status dt {
      font-size: 0.78rem;
      color: var(--cor-texto-secundario);
    }
    .lista-status dd {
      margin: 0.15rem 0 0;
      font-weight: 700;
    }
    .lista-fila {
      list-style: none;
      padding: 0;
      margin: var(--espaco-4) 0 0;
      display: flex;
      flex-direction: column;
      gap: var(--espaco-2);
    }
    .item-fila {
      padding: var(--espaco-2) var(--espaco-3);
      border: 1px solid var(--cor-borda);
      border-radius: var(--raio-sm);
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      justify-content: space-between;
      gap: var(--espaco-2);
    }
    .erro-fila {
      width: 100%;
      color: var(--cor-erro);
    }
    .bloco-conta {
      margin-top: var(--espaco-6);
      padding-top: var(--espaco-4);
      border-top: 1px solid var(--cor-borda);
    }
    .bloco-conta h3 {
      margin: 0 0 0.25rem;
      font-size: 1rem;
    }
    .acoes-modal {
      display: flex;
      justify-content: flex-end;
      gap: var(--espaco-2);
      margin-top: var(--espaco-4);
    }

    @media (min-width: 840px) {
      .grade-preferencias {
        grid-template-columns: repeat(2, 1fr);
        align-items: start;
      }
      .grade-paletas {
        grid-template-columns: repeat(2, 1fr);
      }
    }
  `
})
export class PreferenciasPage {
  readonly tema = inject(TemaService);
  readonly estado = inject(EstadoKairoService);
  readonly sync = inject(SincronizacaoService);
  readonly auth = inject(AutenticacaoService);
  readonly plataforma = inject(ServicoDePlataforma);
  private readonly _router = inject(Router);

  readonly paletas = PALETAS_DISPONIVEIS;
  readonly intervaloSyncSegundos = Math.round(environment.intervaloSyncAutomaticoMs / 1000);
  readonly timeoutSessaoMinutos = environment.timeoutSessaoInativaMinutos;
  readonly exibirModalLogout = signal(false);
  readonly pendenciasLogout = signal(0);
  readonly opcoesTema: Array<{ valor: TemaVisual; rotulo: string }> = [
    { valor: 'Sistema', rotulo: 'Sistema' },
    { valor: 'Claro', rotulo: 'Claro' },
    { valor: 'Escuro', rotulo: 'Escuro' }
  ];

  formatarDataHora = formatarDataHora;

  async definirTema(novoTema: TemaVisual): Promise<void> {
    await this.estado.atualizarPreferenciasVisuaisAsync({ tema: novoTema });
  }

  async definirSuperficie(estilo: EstiloDeSuperficie): Promise<void> {
    await this.estado.atualizarPreferenciasVisuaisAsync({ estiloDeSuperficie: estilo });
  }

  async definirPaleta(paletaId: PaletaId): Promise<void> {
    await this.estado.atualizarPreferenciasVisuaisAsync({ paletaId });
  }

  async alternarEfeitosReduzidos(evento: Event): Promise<void> {
    const marcado = (evento.target as HTMLInputElement).checked;
    await this.estado.atualizarPreferenciasVisuaisAsync({ efeitosReduzidos: marcado });
  }

  async sincronizarAgora(): Promise<void> {
    await this.sync.sincronizarAgoraAsync(true);
  }

  async reenviarFalhas(): Promise<void> {
    await this.sync.reenviarFalhasManualAsync();
  }

  async abrirConfirmacaoLogout(): Promise<void> {
    const pendencias = await this.auth.contarPendenciasAntesDeSairAsync();
    this.pendenciasLogout.set(pendencias);
    this.exibirModalLogout.set(true);
  }

  async sair(): Promise<void> {
    this.exibirModalLogout.set(false);
    await this.auth.logoutAsync();
    this.estado.limparEstadoEmMemoria();
    await this._router.navigate(['/entrar']);
  }
}
