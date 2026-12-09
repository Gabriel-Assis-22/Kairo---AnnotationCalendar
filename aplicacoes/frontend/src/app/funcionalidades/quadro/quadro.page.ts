import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Coluna, Tarefa } from '../../compartilhado/modelos/modelos-dominio';
import { formatarDataCurta } from '../../compartilhado/utilitarios/utilitarios';
import { EstadoKairoService } from '../../nucleo/configuracao/estado-kairo.service';

@Component({
  selector: 'kairo-quadro-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="kairo-pagina">
      <div class="kairo-cabecalho-pagina">
        <div>
          <h1>Quadro Kanban</h1>
          <p class="kairo-texto-suave">Mesmas tarefas sincronizadas em visualizacao por colunas.</p>
        </div>

        <div class="controles-quadro">
          @if (estado.quadrosDoEspaco().length > 0) {
            <select
              class="kairo-select"
              aria-label="Selecionar quadro"
              [value]="quadroSelecionado()?.id ?? ''"
              (change)="selecionarQuadro($event)"
            >
              @for (q of estado.quadrosDoEspaco(); track q.id) {
                <option [value]="q.id">{{ q.nome }}</option>
              }
            </select>
          }

          <button type="button" class="kairo-btn" (click)="exibirModalQuadro.set(true)">+ Quadro</button>
          @if (quadroSelecionado()) {
            <button type="button" class="kairo-btn kairo-btn-primario" (click)="exibirModalColuna.set(true)">
              + Coluna
            </button>
          }
        </div>
      </div>

      @if (!quadroSelecionado()) {
        <div class="kairo-card">
          <p class="kairo-texto-suave">Nenhum quadro criado neste espaco ainda.</p>
          <button type="button" class="kairo-btn kairo-btn-primario" (click)="exibirModalQuadro.set(true)">
            Criar primeiro quadro
          </button>
        </div>
      } @else {
        <!-- Seletor de coluna para celulares (< 840px) -->
        <div class="seletor-coluna-mobile" role="tablist" aria-label="Colunas do quadro">
          @for (col of quadroSelecionado()!.colunas; track col.id) {
            <button
              type="button"
              role="tab"
              class="pill-coluna"
              [class.ativa]="colunaMobileAtiva()?.id === col.id"
              (click)="colunaMobileId.set(col.id)"
            >
              {{ col.nome }} ({{ tarefasDaColuna(col.id).length }})
            </button>
          }
        </div>

        <div class="grade-colunas">
          @for (col of quadroSelecionado()!.colunas; track col.id) {
            <section
              class="coluna-kanban kairo-card"
              [class.ocultar-mobile]="colunaMobileAtiva()?.id !== col.id"
              (dragover)="permitirDrop($event)"
              (drop)="aoSoltarNaColuna($event, col)"
              [attr.aria-label]="'Coluna ' + col.nome"
            >
              <header class="cabecalho-coluna">
                <strong>{{ col.nome }}</strong>
                <span class="kairo-badge kairo-badge-info">{{ tarefasDaColuna(col.id).length }}</span>
              </header>

              <form class="add-rapido-coluna" (ngSubmit)="criarTarefaNaColuna(col)">
                <input
                  type="text"
                  class="kairo-input"
                  [name]="'nova-' + col.id"
                  [(ngModel)]="novosTitulosPorColuna[col.id]"
                  placeholder="+ Adicionar tarefa nesta coluna"
                  [attr.aria-label]="'Adicionar tarefa em ' + col.nome"
                />
              </form>

              <div class="lista-cartoes">
                @for (tarefa of tarefasDaColuna(col.id); track tarefa.id; let idx = $index; let total = $count) {
                  <article
                    class="cartao-kanban"
                    draggable="true"
                    (dragstart)="aoIniciarArrasto($event, tarefa)"
                  >
                    <div class="cartao-topo">
                      <strong>{{ tarefa.titulo }}</strong>
                      <span class="kairo-badge kairo-badge-alerta">{{ tarefa.prioridade }}</span>
                    </div>

                    @if (tarefa.dataDePrazo) {
                      <p class="kairo-texto-suave cartao-prazo">Prazo: {{ formatarData(tarefa.dataDePrazo) }}</p>
                    }

                    <!-- Alternativa obrigatoria ao drag-and-drop para acessibilidade e mobile -->
                    <div class="acoes-cartao">
                      <select
                        class="kairo-select select-mover"
                        [attr.aria-label]="'Mover ' + tarefa.titulo + ' para outra coluna'"
                        [value]="col.id"
                        (change)="moverPorSelect(tarefa, $event)"
                      >
                        @for (destino of quadroSelecionado()!.colunas; track destino.id) {
                          <option [value]="destino.id">{{ destino.nome }}</option>
                        }
                      </select>

                      <button
                        type="button"
                        class="kairo-btn kairo-btn-compacto"
                        [disabled]="idx === 0"
                        (click)="reordenarNaColuna(tarefa, col, idx - 1)"
                        aria-label="Mover para cima"
                      >
                        ↑
                      </button>
                      <button
                        type="button"
                        class="kairo-btn kairo-btn-compacto"
                        [disabled]="idx === total - 1"
                        (click)="reordenarNaColuna(tarefa, col, idx + 1)"
                        aria-label="Mover para baixo"
                      >
                        ↓
                      </button>
                    </div>
                  </article>
                } @empty {
                  <p class="kairo-texto-suave vazio-coluna">Nenhuma tarefa nesta coluna.</p>
                }
              </div>
            </section>
          }
        </div>
      }
    </div>

    <!-- Modal Novo Quadro -->
    @if (exibirModalQuadro()) {
      <div class="kairo-modal-backdrop" role="dialog" aria-modal="true" aria-labelledby="titulo-novo-quadro">
        <div class="kairo-modal-painel superficie-regional">
          <h2 id="titulo-novo-quadro">Novo quadro Kanban</h2>
          <form (ngSubmit)="criarQuadro()">
            <div class="kairo-campo">
              <label for="q-nome">Nome do quadro *</label>
              <input id="q-nome" name="nomeQuadro" class="kairo-input" required [(ngModel)]="novoQuadroNome" />
            </div>
            <div class="acoes-modal">
              <button type="button" class="kairo-btn" (click)="exibirModalQuadro.set(false)">Cancelar</button>
              <button type="submit" class="kairo-btn kairo-btn-primario">Criar quadro</button>
            </div>
          </form>
        </div>
      </div>
    }

    <!-- Modal Nova Coluna -->
    @if (exibirModalColuna()) {
      <div class="kairo-modal-backdrop" role="dialog" aria-modal="true" aria-labelledby="titulo-nova-coluna">
        <div class="kairo-modal-painel superficie-regional">
          <h2 id="titulo-nova-coluna">Nova coluna</h2>
          <form (ngSubmit)="criarColuna()">
            <div class="kairo-campo">
              <label for="c-nome">Nome da coluna *</label>
              <input id="c-nome" name="nomeColuna" class="kairo-input" required [(ngModel)]="novaColunaNome" />
            </div>
            <div class="kairo-campo">
              <label class="checkbox-linha">
                <input type="checkbox" name="conclui" [(ngModel)]="novaColunaConclui" />
                Mover para esta coluna conclui a tarefa automaticamente
              </label>
            </div>
            <div class="acoes-modal">
              <button type="button" class="kairo-btn" (click)="exibirModalColuna.set(false)">Cancelar</button>
              <button type="submit" class="kairo-btn kairo-btn-primario">Adicionar</button>
            </div>
          </form>
        </div>
      </div>
    }
  `,
  styles: `
    .controles-quadro {
      display: flex;
      gap: var(--espaco-2);
      flex-wrap: wrap;
      align-items: center;
    }
    .seletor-coluna-mobile {
      display: flex;
      gap: var(--espaco-2);
      overflow-x: auto;
      padding-bottom: var(--espaco-2);
      margin-bottom: var(--espaco-3);
    }
    .pill-coluna {
      min-height: 40px;
      padding: 0 var(--espaco-3);
      border-radius: var(--raio-pill);
      border: 1px solid var(--cor-borda);
      background: var(--cor-superficie);
      color: var(--cor-texto-principal);
      font-weight: 600;
      white-space: nowrap;
      cursor: pointer;
    }
    .pill-coluna.ativa {
      background: var(--cor-destaque);
      border-color: var(--cor-destaque);
      color: var(--cor-destaque-contraste);
    }
    .grade-colunas {
      display: grid;
      grid-template-columns: 1fr;
      gap: var(--espaco-4);
    }
    .ocultar-mobile {
      display: none;
    }
    .cabecalho-coluna {
      display: flex;
      align-items: center;
      justify-content: space-between;
      margin-bottom: var(--espaco-3);
    }
    .add-rapido-coluna {
      margin-bottom: var(--espaco-3);
    }
    .lista-cartoes {
      display: flex;
      flex-direction: column;
      gap: var(--espaco-3);
    }
    .cartao-kanban {
      padding: var(--espaco-3);
      border-radius: var(--raio-sm);
      border: 1px solid var(--cor-borda);
      background: var(--cor-superficie-elevada);
    }
    .cartao-topo {
      display: flex;
      align-items: flex-start;
      justify-content: space-between;
      gap: var(--espaco-2);
    }
    .cartao-prazo {
      margin: 0.35rem 0 0;
    }
    .acoes-cartao {
      display: flex;
      align-items: center;
      gap: 0.35rem;
      margin-top: var(--espaco-3);
    }
    .select-mover {
      min-height: 36px;
      padding: 0.25rem 0.45rem;
      font-size: 0.82rem;
      flex: 1;
      min-width: 0;
    }
    .vazio-coluna {
      text-align: center;
      padding: var(--espaco-4) 0;
    }
    .checkbox-linha {
      display: flex;
      align-items: center;
      gap: var(--espaco-2);
    }
    .acoes-modal {
      display: flex;
      justify-content: flex-end;
      gap: var(--espaco-2);
      margin-top: var(--espaco-4);
    }

    @media (min-width: 840px) {
      .seletor-coluna-mobile {
        display: none;
      }
      .ocultar-mobile {
        display: block;
      }
      .grade-colunas {
        grid-template-columns: repeat(auto-fit, minmax(270px, 1fr));
        align-items: start;
      }
    }
  `
})
export class QuadroPage {
  readonly estado = inject(EstadoKairoService);

  readonly quadroIdSelecionado = signal<string | null>(null);
  readonly colunaMobileId = signal<string | null>(null);
  readonly exibirModalQuadro = signal(false);
  readonly exibirModalColuna = signal(false);

  novoQuadroNome = '';
  novaColunaNome = '';
  novaColunaConclui = false;
  novosTitulosPorColuna: Record<string, string> = {};

  private _tarefaArrastada: Tarefa | null = null;

  readonly quadroSelecionado = computed(() => {
    const quadros = this.estado.quadrosDoEspaco();
    const escolhido = this.quadroIdSelecionado();
    const encontrado = quadros.find((q) => q.id === escolhido) ?? quadros[0];
    return encontrado ? encontrado : null;
  });

  readonly colunaMobileAtiva = computed(() => {
    const quadro = this.quadroSelecionado();
    if (!quadro || quadro.colunas.length === 0) return null;
    const id = this.colunaMobileId();
    return quadro.colunas.find((c) => c.id === id) ?? quadro.colunas[0];
  });

  formatarData = formatarDataCurta;

  selecionarQuadro(evento: Event): void {
    const id = (evento.target as HTMLSelectElement).value;
    this.quadroIdSelecionado.set(id || null);
    this.colunaMobileId.set(null);
  }

  tarefasDaColuna(colunaId: string): Tarefa[] {
    const quadro = this.quadroSelecionado();
    if (!quadro) return [];
    return this.estado
      .tarefasDoEspaco()
      .filter((t) => t.colunaId === colunaId || (!t.colunaId && quadro.colunas[0]?.id === colunaId && t.situacao !== 'Concluida'))
      .sort((a, b) => a.posicao - b.posicao);
  }

  async criarTarefaNaColuna(coluna: Coluna): Promise<void> {
    const titulo = (this.novosTitulosPorColuna[coluna.id] ?? '').trim();
    const quadro = this.quadroSelecionado();
    if (!titulo || !quadro) return;

    await this.estado.criarTarefaAsync({
      titulo,
      prioridade: 'Media',
      quadroId: quadro.id,
      colunaId: coluna.id
    });
    this.novosTitulosPorColuna[coluna.id] = '';
  }

  aoIniciarArrasto(evento: DragEvent, tarefa: Tarefa): void {
    this._tarefaArrastada = tarefa;
    evento.dataTransfer?.setData('text/plain', tarefa.id);
  }

  permitirDrop(evento: DragEvent): void {
    evento.preventDefault();
  }

  async aoSoltarNaColuna(evento: DragEvent, colunaDestino: Coluna): Promise<void> {
    evento.preventDefault();
    const quadro = this.quadroSelecionado();
    if (!this._tarefaArrastada || !quadro) return;

    const novaPos = this.tarefasDaColuna(colunaDestino.id).length;
    await this.estado.moverTarefaNoQuadroAsync(this._tarefaArrastada, quadro.id, colunaDestino, novaPos);
    this._tarefaArrastada = null;
  }

  async moverPorSelect(tarefa: Tarefa, evento: Event): Promise<void> {
    const colunaId = (evento.target as HTMLSelectElement).value;
    const quadro = this.quadroSelecionado();
    const destino = quadro?.colunas.find((c) => c.id === colunaId);
    if (!quadro || !destino) return;

    const novaPos = this.tarefasDaColuna(destino.id).length;
    await this.estado.moverTarefaNoQuadroAsync(tarefa, quadro.id, destino, novaPos);
  }

  async reordenarNaColuna(tarefa: Tarefa, coluna: Coluna, novaPosicao: number): Promise<void> {
    const quadro = this.quadroSelecionado();
    if (!quadro) return;
    await this.estado.moverTarefaNoQuadroAsync(tarefa, quadro.id, coluna, Math.max(0, novaPosicao));
  }

  async criarQuadro(): Promise<void> {
    if (!this.novoQuadroNome.trim()) return;
    const criado = await this.estado.criarQuadroAsync(this.novoQuadroNome);
    this.quadroIdSelecionado.set(criado.id);
    this.novoQuadroNome = '';
    this.exibirModalQuadro.set(false);
  }

  async criarColuna(): Promise<void> {
    const quadro = this.quadroSelecionado();
    if (!quadro || !this.novaColunaNome.trim()) return;
    await this.estado.adicionarColunaAsync(quadro.id, this.novaColunaNome, this.novaColunaConclui);
    this.novaColunaNome = '';
    this.novaColunaConclui = false;
    this.exibirModalColuna.set(false);
  }
}
