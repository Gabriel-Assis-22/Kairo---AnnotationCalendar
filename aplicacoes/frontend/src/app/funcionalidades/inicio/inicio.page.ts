import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Lembrete, Tarefa } from '../../compartilhado/modelos/modelos-dominio';
import { chaveDiaLocal, formatarDataCurta, formatarDataHora } from '../../compartilhado/utilitarios/utilitarios';
import { EstadoKairoService } from '../../nucleo/configuracao/estado-kairo.service';

@Component({
  selector: 'kairo-inicio-page',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="kairo-pagina">
      <div class="kairo-cabecalho-pagina">
        <div>
          <h1>Inicio</h1>
          <p class="kairo-texto-suave">
            Espaco ativo: <strong>{{ estado.espacoAtivo()?.nome ?? 'Pessoal' }}</strong>
          </p>
        </div>
        <a routerLink="/app/tarefas" class="kairo-btn kairo-btn-primario">Ver todas as tarefas</a>
      </div>

      <!-- Barra de criacao rapida offline-first -->
      <form class="kairo-card criacao-rapida" (ngSubmit)="criarTarefaRapida()">
        <input
          type="text"
          name="tituloRapido"
          class="kairo-input"
          [(ngModel)]="tituloRapido"
          placeholder="Adicionar nova tarefa rapidamente neste espaco..."
          aria-label="Adicionar nova tarefa rapidamente"
        />
        <button type="submit" class="kairo-btn kairo-btn-primario" [disabled]="!tituloRapido.trim()">
          Adicionar
        </button>
      </form>

      <!-- Lembretes vencidos -->
      @if (estado.lembretesVencidos().length > 0) {
        <section class="kairo-alerta kairo-alerta-info" aria-label="Lembretes vencidos">
          <strong>Lembretes pendentes ({{ estado.lembretesVencidos().length }})</strong>
          <div class="lista-lembretes-topo">
            @for (lembrete of estado.lembretesVencidos(); track lembrete.id) {
              <div class="linha-lembrete">
                <span>{{ lembrete.titulo }} — {{ formatarDataHora(lembrete.dataHoraDisparo) }}</span>
                <button
                  type="button"
                  class="kairo-btn kairo-btn-compacto"
                  (click)="marcarLembreteLido(lembrete)"
                >
                  Concluir alerta
                </button>
              </div>
            }
          </div>
        </section>
      }

      <!-- Indicadores rapidos -->
      <section class="grade-metricas" aria-label="Resumo geral">
        <div class="kairo-card metrica">
          <span class="kairo-texto-suave">Pendentes</span>
          <strong>{{ pendentesCount() }}</strong>
        </div>
        <div class="kairo-card metrica">
          <span class="kairo-texto-suave">Atrasadas</span>
          <strong class="texto-erro">{{ atrasadas().length }}</strong>
        </div>
        <div class="kairo-card metrica">
          <span class="kairo-texto-suave">Compromissos hoje</span>
          <strong>{{ compromissosHoje().length }}</strong>
        </div>
        <div class="kairo-card metrica">
          <span class="kairo-texto-suave">Concluidas</span>
          <strong class="texto-sucesso">{{ concluidasCount() }}</strong>
        </div>
      </section>

      <div class="grade-secoes">
        <section class="kairo-card" aria-labelledby="sec-atrasadas">
          <h2 id="sec-atrasadas">Atrasadas e para hoje</h2>
          @if (atrasadasEHoje().length === 0) {
            <p class="kairo-texto-suave">Tudo em dia por aqui.</p>
          } @else {
            <ul class="lista-resumo">
              @for (tarefa of atrasadasEHoje(); track tarefa.id) {
                <li class="item-resumo">
                  <button
                    type="button"
                    class="check-btn"
                    (click)="alternarTarefa(tarefa)"
                    [attr.aria-label]="'Concluir ' + tarefa.titulo"
                  >
                    ○
                  </button>
                  <div class="item-texto">
                    <strong>{{ tarefa.titulo }}</strong>
                    <span class="kairo-texto-suave">
                      Prazo: {{ formatarData(tarefa.dataDePrazo) }} • {{ tarefa.prioridade }}
                    </span>
                  </div>
                </li>
              }
            </ul>
          }
        </section>

        <section class="kairo-card" aria-labelledby="sec-compromissos">
          <div class="cabecalho-secao">
            <h2 id="sec-compromissos">Agenda de hoje</h2>
            <a routerLink="/app/calendario" class="link-sutil">Abrir calendario</a>
          </div>
          @if (compromissosHoje().length === 0) {
            <p class="kairo-texto-suave">Nenhum compromisso agendado para hoje.</p>
          } @else {
            <ul class="lista-resumo">
              @for (comp of compromissosHoje(); track comp.id) {
                <li class="item-resumo">
                  <span class="kairo-badge kairo-badge-info">
                    {{ comp.diaInteiro ? 'Dia inteiro' : formatarHora(comp.dataDeInicio) }}
                  </span>
                  <div class="item-texto">
                    <strong>{{ comp.titulo }}</strong>
                    @if (comp.local) {
                      <span class="kairo-texto-suave">{{ comp.local }}</span>
                    }
                  </div>
                </li>
              }
            </ul>
          }
        </section>

        <section class="kairo-card" aria-labelledby="sec-proximas">
          <div class="cabecalho-secao">
            <h2 id="sec-proximas">Proximas entregas</h2>
            <a routerLink="/app/quadro" class="link-sutil">Abrir Kanban</a>
          </div>
          @if (proximasEntregas().length === 0) {
            <p class="kairo-texto-suave">Nenhuma entrega futura cadastrada com prazo.</p>
          } @else {
            <ul class="lista-resumo">
              @for (tarefa of proximasEntregas(); track tarefa.id) {
                <li class="item-resumo">
                  <span class="kairo-badge kairo-badge-alerta">{{ formatarData(tarefa.dataDePrazo) }}</span>
                  <div class="item-texto">
                    <strong>{{ tarefa.titulo }}</strong>
                    <span class="kairo-texto-suave">Prioridade {{ tarefa.prioridade }}</span>
                  </div>
                </li>
              }
            </ul>
          }
        </section>
      </div>
    </div>
  `,
  styles: `
    .criacao-rapida {
      display: flex;
      gap: var(--espaco-2);
      flex-wrap: wrap;
      margin-bottom: var(--espaco-4);
    }
    .criacao-rapida .kairo-input {
      flex: 1;
      min-width: 200px;
    }
    .lista-lembretes-topo {
      display: flex;
      flex-direction: column;
      gap: var(--espaco-2);
      margin-top: var(--espaco-2);
    }
    .linha-lembrete {
      display: flex;
      align-items: center;
      justify-content: space-between;
      flex-wrap: wrap;
      gap: var(--espaco-2);
    }
    .grade-metricas {
      display: grid;
      grid-template-columns: repeat(2, 1fr);
      gap: var(--espaco-3);
      margin-bottom: var(--espaco-4);
    }
    .metrica {
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
    }
    .metrica strong {
      font-size: 1.6rem;
    }
    .texto-erro { color: var(--cor-erro); }
    .texto-sucesso { color: var(--cor-sucesso); }
    .grade-secoes {
      display: grid;
      grid-template-columns: 1fr;
      gap: var(--espaco-4);
    }
    .grade-secoes h2 {
      margin: 0 0 var(--espaco-3);
      font-size: 1.1rem;
    }
    .cabecalho-secao {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: var(--espaco-2);
      margin-bottom: var(--espaco-3);
    }
    .cabecalho-secao h2 { margin: 0; }
    .link-sutil {
      color: var(--cor-destaque);
      font-weight: 600;
      font-size: 0.875rem;
      text-decoration: none;
    }
    .lista-resumo {
      list-style: none;
      margin: 0;
      padding: 0;
      display: flex;
      flex-direction: column;
      gap: var(--espaco-2);
    }
    .item-resumo {
      display: flex;
      align-items: flex-start;
      gap: var(--espaco-3);
      padding: var(--espaco-2) 0;
      border-bottom: 1px solid var(--cor-borda);
    }
    .item-resumo:last-child { border-bottom: 0; }
    .item-texto {
      display: flex;
      flex-direction: column;
      gap: 0.15rem;
      min-width: 0;
    }
    .check-btn {
      width: 32px;
      height: 32px;
      border-radius: 50%;
      border: 1px solid var(--cor-borda-forte);
      background: transparent;
      color: var(--cor-destaque);
      cursor: pointer;
      flex-shrink: 0;
    }

    @media (min-width: 840px) {
      .grade-metricas {
        grid-template-columns: repeat(4, 1fr);
      }
      .grade-secoes {
        grid-template-columns: repeat(2, 1fr);
      }
    }
  `
})
export class InicioPage {
  readonly estado = inject(EstadoKairoService);
  tituloRapido = '';

  readonly pendentesCount = computed(
    () => this.estado.tarefasDoEspaco().filter((t) => t.situacao !== 'Concluida').length
  );

  readonly concluidasCount = computed(
    () => this.estado.tarefasDoEspaco().filter((t) => t.situacao === 'Concluida').length
  );

  readonly atrasadas = computed(() => {
    const inicioHoje = new Date();
    inicioHoje.setHours(0, 0, 0, 0);
    return this.estado.tarefasDoEspaco().filter(
      (t) => t.situacao !== 'Concluida' && t.dataDePrazo && new Date(t.dataDePrazo).getTime() < inicioHoje.getTime()
    );
  });

  readonly atrasadasEHoje = computed(() => {
    const fimHoje = new Date();
    fimHoje.setHours(23, 59, 59, 999);
    return this.estado
      .tarefasDoEspaco()
      .filter((t) => t.situacao !== 'Concluida' && t.dataDePrazo && new Date(t.dataDePrazo).getTime() <= fimHoje.getTime())
      .sort((a, b) => (a.dataDePrazo ?? '').localeCompare(b.dataDePrazo ?? ''))
      .slice(0, 8);
  });

  readonly proximasEntregas = computed(() => {
    const fimHoje = new Date();
    fimHoje.setHours(23, 59, 59, 999);
    return this.estado
      .tarefasDoEspaco()
      .filter((t) => t.situacao !== 'Concluida' && t.dataDePrazo && new Date(t.dataDePrazo).getTime() > fimHoje.getTime())
      .sort((a, b) => (a.dataDePrazo ?? '').localeCompare(b.dataDePrazo ?? ''))
      .slice(0, 8);
  });

  readonly compromissosHoje = computed(() => {
    const hoje = chaveDiaLocal(new Date());
    return this.estado.compromissosDoEspaco().filter((c) => {
      const ini = chaveDiaLocal(new Date(c.dataDeInicio));
      const fim = chaveDiaLocal(new Date(c.dataDeFim));
      return hoje >= ini && hoje <= fim;
    });
  });

  formatarData = formatarDataCurta;
  formatarDataHora = formatarDataHora;

  formatarHora(iso: string): string {
    return new Intl.DateTimeFormat('pt-BR', { hour: '2-digit', minute: '2-digit' }).format(new Date(iso));
  }

  async criarTarefaRapida(): Promise<void> {
    const titulo = this.tituloRapido.trim();
    if (!titulo) return;
    await this.estado.criarTarefaAsync({ titulo, prioridade: 'Media' });
    this.tituloRapido = '';
  }

  async alternarTarefa(tarefa: Tarefa): Promise<void> {
    await this.estado.alternarConclusaoTarefaAsync(tarefa);
  }

  async marcarLembreteLido(lembrete: Lembrete): Promise<void> {
    await this.estado.marcarLembreteDisparadoAsync(lembrete);
  }
}
