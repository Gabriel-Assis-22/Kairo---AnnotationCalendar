import { ChangeDetectionStrategy, Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { App } from '@capacitor/app';
import { AutenticacaoService } from '../nucleo/autenticacao/autenticacao.service';
import { EstadoKairoService } from '../nucleo/configuracao/estado-kairo.service';
import { ServicoDePlataforma } from '../nucleo/plataforma/servico-de-plataforma';
import { SincronizacaoService } from '../nucleo/sincronizacao/sincronizacao.service';

@Component({
  selector: 'kairo-shell-principal',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterLink, RouterLinkActive],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="shell-layout">
      <!-- Sidebar Desktop (>= 840px) -->
      <aside class="sidebar superficie-regional" aria-label="Navegacao principal">
        <div class="marca">
          <span class="logo-k">K</span>
          <div>
            <strong>Kairo</strong>
            <small>{{ auth.usuario()?.nome }}</small>
          </div>
        </div>

        <div class="seletor-espaco">
          <label for="espaco-desktop">Espaco de trabalho</label>
          <select
            id="espaco-desktop"
            class="kairo-select"
            [value]="estado.espacoAtivo()?.id ?? ''"
            (change)="trocarEspaco($event)"
          >
            @for (espaco of estado.espacosAtivos(); track espaco.id) {
              <option [value]="espaco.id">{{ espaco.nome }}</option>
            }
          </select>
        </div>

        <nav class="nav-lista">
          <a routerLink="/app/inicio" routerLinkActive="ativo" class="nav-item">Inicio</a>
          <a routerLink="/app/tarefas" routerLinkActive="ativo" class="nav-item">Tarefas</a>
          <a routerLink="/app/quadro" routerLinkActive="ativo" class="nav-item">Kanban</a>
          <a routerLink="/app/calendario" routerLinkActive="ativo" class="nav-item">Calendario</a>
          <a routerLink="/app/anotacoes" routerLinkActive="ativo" class="nav-item">Anotacoes</a>
          <a routerLink="/app/lembretes" routerLinkActive="ativo" class="nav-item">
            Lembretes e Espacos
            @if (estado.lembretesVencidos().length > 0) {
              <span class="kairo-badge kairo-badge-alerta">{{ estado.lembretesVencidos().length }}</span>
            }
          </a>
          <a routerLink="/app/preferencias" routerLinkActive="ativo" class="nav-item">Preferencias</a>
        </nav>

        <div class="rodape-sidebar">
          <button
            type="button"
            class="kairo-btn kairo-btn-compacto btn-sync"
            [disabled]="sync.sincronizando()"
            (click)="sincronizarManual()"
          >
            <span class="ponto-status" [attr.data-status]="sync.statusVisual()"></span>
            {{ rotuloStatusSync() }}
          </button>

          <button type="button" class="kairo-btn kairo-btn-compacto" (click)="confirmarLogout()">
            Encerrar sessao
          </button>
        </div>
      </aside>

      <div class="coluna-conteudo">
        <!-- Cabecalho compacto Mobile (< 840px) -->
        <header class="header-mobile superficie-regional">
          <div class="header-mobile-linha">
            <select
              aria-label="Espaco de trabalho ativo"
              class="kairo-select select-compacto"
              [value]="estado.espacoAtivo()?.id ?? ''"
              (change)="trocarEspaco($event)"
            >
              @for (espaco of estado.espacosAtivos(); track espaco.id) {
                <option [value]="espaco.id">{{ espaco.nome }}</option>
              }
            </select>

            <button
              type="button"
              class="kairo-btn kairo-btn-compacto"
              [disabled]="sync.sincronizando()"
              (click)="sincronizarManual()"
              aria-label="Estado da sincronizacao"
            >
              <span class="ponto-status" [attr.data-status]="sync.statusVisual()"></span>
              {{ rotuloStatusSync() }}
            </button>

            <a routerLink="/app/preferencias" class="kairo-btn kairo-btn-compacto" aria-label="Preferencias">
              Ajustes
            </a>

            <button
              type="button"
              class="kairo-btn kairo-btn-compacto kairo-btn-perigo"
              (click)="confirmarLogout()"
              aria-label="Encerrar sessao"
            >
              Sair
            </button>
          </div>
        </header>

        @if (auth.sessaoExpiradaRequerLogin()) {
          <div class="faixa-sessao" role="alert">
            <span>Sessao expirada no servidor. Seus dados locais estao salvos — faca login para sincronizar.</span>
            <a routerLink="/entrar" class="kairo-btn kairo-btn-compacto kairo-btn-primario">Reautenticar</a>
          </div>
        }

        <main class="area-principal">
          <router-outlet></router-outlet>
        </main>

        <!-- Barra de navegacao inferior Mobile / Android (< 840px) -->
        <nav class="tabs-mobile superficie-regional" aria-label="Navegacao inferior">
          <a routerLink="/app/inicio" routerLinkActive="ativo" class="tab-item">Inicio</a>
          <a routerLink="/app/tarefas" routerLinkActive="ativo" class="tab-item">Tarefas</a>
          <a routerLink="/app/quadro" routerLinkActive="ativo" class="tab-item">Kanban</a>
          <a routerLink="/app/calendario" routerLinkActive="ativo" class="tab-item">Agenda</a>
          <a routerLink="/app/anotacoes" routerLinkActive="ativo" class="tab-item">Notas</a>
          <a routerLink="/app/lembretes" routerLinkActive="ativo" class="tab-item">Alertas</a>
        </nav>
      </div>
    </div>

    @if (exibirModalLogout()) {
      <div class="kairo-modal-backdrop" role="dialog" aria-modal="true" aria-labelledby="titulo-logout">
        <div class="kairo-modal-painel superficie-regional">
          <h2 id="titulo-logout">Encerrar sessao?</h2>
          @if (pendenciasLogout() > 0) {
            <div class="kairo-alerta kairo-alerta-erro">
              Voce possui {{ pendenciasLogout() }} alteracao(oes) local(is) ainda nao sincronizadas.
              Ao encerrar a sessao, os dados locais serao limpos deste dispositivo.
            </div>
          } @else {
            <p class="kairo-texto-suave">Os dados locais serao removidos deste dispositivo ao sair.</p>
          }
          <div class="acoes-modal">
            <button type="button" class="kairo-btn" (click)="exibirModalLogout.set(false)">Cancelar</button>
            <button type="button" class="kairo-btn kairo-btn-perigo" (click)="executarLogout()">Confirmar saida</button>
          </div>
        </div>
      </div>
    }
  `,
  styles: `
    .shell-layout {
      display: flex;
      min-height: 100dvh;
      width: 100%;
    }
    .sidebar {
      display: none;
    }
    .coluna-conteudo {
      flex: 1;
      min-width: 0;
      display: flex;
      flex-direction: column;
      min-height: 100dvh;
    }
    .header-mobile {
      position: sticky;
      top: 0;
      z-index: 40;
      padding: calc(env(safe-area-inset-top, 0px) + 0.5rem) var(--espaco-3) 0.5rem;
      border-left: 0;
      border-right: 0;
      border-top: 0;
    }
    .header-mobile-linha {
      display: flex;
      align-items: center;
      gap: var(--espaco-2);
    }
    .select-compacto {
      min-height: 36px;
      padding: 0.25rem 0.5rem;
      flex: 1;
      min-width: 0;
    }
    .faixa-sessao {
      display: flex;
      align-items: center;
      justify-content: space-between;
      flex-wrap: wrap;
      gap: var(--espaco-2);
      padding: var(--espaco-3) var(--espaco-4);
      background: var(--cor-alerta-fundo);
      color: var(--cor-alerta);
      font-weight: 600;
      font-size: 0.875rem;
    }
    .area-principal {
      flex: 1;
      padding-bottom: calc(88px + env(safe-area-inset-bottom, 0px));
    }
    .tabs-mobile {
      position: fixed;
      bottom: 0;
      left: 0;
      right: 0;
      z-index: 50;
      display: grid;
      grid-template-columns: repeat(6, 1fr);
      padding: 0.3rem 0.2rem calc(0.3rem + env(safe-area-inset-bottom, 0px));
      border-left: 0;
      border-right: 0;
      border-bottom: 0;
    }
    .tab-item {
      display: flex;
      align-items: center;
      justify-content: center;
      min-height: 44px;
      text-decoration: none;
      color: var(--cor-texto-secundario);
      font-size: 0.72rem;
      font-weight: 600;
      border-radius: var(--raio-sm);
      text-align: center;
      padding: 0.25rem;
    }
    .tab-item.ativo {
      color: var(--cor-destaque);
      background: var(--cor-secundaria-suave);
    }
    .ponto-status {
      width: 9px;
      height: 9px;
      border-radius: 50%;
      background: var(--cor-sucesso);
      display: inline-block;
      flex-shrink: 0;
    }
    .ponto-status[data-status='Offline'] { background: var(--cor-texto-secundario); }
    .ponto-status[data-status='Sincronizando'] { background: var(--cor-informacao); }
    .ponto-status[data-status='Pendente'] { background: var(--cor-alerta); }
    .ponto-status[data-status='Erro'],
    .ponto-status[data-status='Conflito'] { background: var(--cor-erro); }
    .acoes-modal {
      display: flex;
      justify-content: flex-end;
      gap: var(--espaco-2);
      margin-top: var(--espaco-4);
    }

    @media (min-width: 840px) {
      .sidebar {
        display: flex;
        flex-direction: column;
        width: 260px;
        flex-shrink: 0;
        position: sticky;
        top: 0;
        height: 100dvh;
        padding: var(--espaco-5) var(--espaco-4);
        gap: var(--espaco-4);
        border-top: 0;
        border-bottom: 0;
        border-left: 0;
      }
      .header-mobile,
      .tabs-mobile {
        display: none;
      }
      .area-principal {
        padding-bottom: var(--espaco-8);
      }
      .marca {
        display: flex;
        align-items: center;
        gap: var(--espaco-3);
      }
      .marca small {
        display: block;
        color: var(--cor-texto-secundario);
        font-size: 0.8rem;
      }
      .logo-k {
        width: 40px;
        height: 40px;
        border-radius: var(--raio-sm);
        background: var(--cor-secundaria);
        color: #ffffff;
        display: grid;
        place-items: center;
        font-weight: 800;
        font-size: 1.2rem;
      }
      .seletor-espaco {
        display: flex;
        flex-direction: column;
        gap: 0.35rem;
      }
      .seletor-espaco label {
        font-size: 0.78rem;
        font-weight: 700;
        text-transform: uppercase;
        letter-spacing: 0.04em;
        color: var(--cor-texto-secundario);
      }
      .nav-lista {
        display: flex;
        flex-direction: column;
        gap: 0.25rem;
        flex: 1;
      }
      .nav-item {
        display: flex;
        align-items: center;
        justify-content: space-between;
        min-height: 44px;
        padding: 0 var(--espaco-3);
        border-radius: var(--raio-sm);
        text-decoration: none;
        color: var(--cor-texto-principal);
        font-weight: 600;
        font-size: 0.9375rem;
      }
      .nav-item:hover {
        background: var(--cor-secundaria-suave);
      }
      .nav-item.ativo {
        background: var(--cor-destaque);
        color: var(--cor-destaque-contraste);
      }
      .rodape-sidebar {
        display: flex;
        flex-direction: column;
        gap: var(--espaco-2);
        padding-top: var(--espaco-3);
        border-top: 1px solid var(--cor-borda);
      }
      .btn-sync {
        justify-content: flex-start;
      }
    }
  `
})
export class ShellPrincipalComponent implements OnInit, OnDestroy {
  readonly auth = inject(AutenticacaoService);
  readonly estado = inject(EstadoKairoService);
  readonly sync = inject(SincronizacaoService);
  private readonly _plataforma = inject(ServicoDePlataforma);
  private readonly _router = inject(Router);

  readonly exibirModalLogout = signal(false);
  readonly pendenciasLogout = signal(0);

  async ngOnInit(): Promise<void> {
    if (!this.estado.carregado()) {
      await this.estado.inicializarAposLoginAsync();
    }

    this.auth.iniciarMonitorDeInatividade(() => {
      // Limpa apenas a memoria (NUNCA o banco local/fila) e redireciona para login.
      this.estado.limparEstadoEmMemoria();
      void this._router.navigate(['/entrar']);
    });

    if (this._plataforma.ehAndroid) {
      await App.addListener('backButton', ({ canGoBack }) => {
        if (canGoBack) {
          window.history.back();
        } else {
          void App.minimizeApp();
        }
      });
    }
  }

  ngOnDestroy(): void {
    this.auth.pararMonitorDeInatividade();
  }

  rotuloStatusSync(): string {
    const status = this.sync.statusVisual();
    const qtd = this.sync.pendentes().length;
    switch (status) {
      case 'Offline':
        return qtd > 0 ? `Offline (${qtd})` : 'Offline';
      case 'Sincronizando':
        return 'Sincronizando...';
      case 'Pendente':
        return `Pendente (${qtd})`;
      case 'Conflito':
        return 'Conflito';
      case 'Erro':
        return 'Falha sync';
      default:
        return 'Sincronizado';
    }
  }

  async trocarEspaco(evento: Event): Promise<void> {
    const id = (evento.target as HTMLSelectElement).value;
    if (id) {
      await this.estado.selecionarEspacoAsync(id);
    }
  }

  async sincronizarManual(): Promise<void> {
    await this.sync.sincronizarAgoraAsync(true);
  }

  async confirmarLogout(): Promise<void> {
    const pendencias = await this.auth.contarPendenciasAntesDeSairAsync();
    this.pendenciasLogout.set(pendencias);
    this.exibirModalLogout.set(true);
  }

  async executarLogout(): Promise<void> {
    this.exibirModalLogout.set(false);
    await this.auth.logoutAsync();
    this.estado.limparEstadoEmMemoria();
    await this._router.navigate(['/entrar']);
  }
}
