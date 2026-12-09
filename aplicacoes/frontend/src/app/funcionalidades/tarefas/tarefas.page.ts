import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PainelAnexosComponent } from '../../compartilhado/componentes/painel-anexos.component';
import {
  Etiqueta,
  PrioridadeTarefa,
  SituacaoTarefa,
  Tarefa
} from '../../compartilhado/modelos/modelos-dominio';
import {
  formatarDataCurta,
  formatarDataHora,
  paraInputDate,
  paraInputDateTimeLocal
} from '../../compartilhado/utilitarios/utilitarios';
import { EstadoKairoService } from '../../nucleo/configuracao/estado-kairo.service';

@Component({
  selector: 'kairo-tarefas-page',
  standalone: true,
  imports: [CommonModule, FormsModule, PainelAnexosComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="kairo-pagina">
      <div class="kairo-cabecalho-pagina">
        <div>
          <h1>Tarefas</h1>
          <p class="kairo-texto-suave">{{ tarefasFiltradas().length }} tarefa(s) exibida(s)</p>
        </div>
        <div class="acoes-topo">
          <button type="button" class="kairo-btn" (click)="exibirModalEtiquetas.set(true)">Etiquetas</button>
          <button type="button" class="kairo-btn kairo-btn-primario" (click)="abrirNovaTarefa()">+ Nova tarefa</button>
        </div>
      </div>

      <!-- Filtros e ordenacao -->
      <section class="kairo-card barra-filtros" aria-label="Filtros de tarefas">
        <input
          type="search"
          class="kairo-input"
          [ngModel]="busca()"
          (ngModelChange)="busca.set($event)"
          placeholder="Buscar por titulo ou descricao..."
          aria-label="Buscar tarefas"
        />

        <select class="kairo-select" [ngModel]="filtroSituacao()" (ngModelChange)="filtroSituacao.set($event)" aria-label="Filtrar situacao">
          <option value="Todas">Todas situacoes</option>
          <option value="Abertas">Abertas</option>
          <option value="Pendente">Pendentes</option>
          <option value="EmAndamento">Em andamento</option>
          <option value="Concluida">Concluidas</option>
        </select>

        <select class="kairo-select" [ngModel]="filtroPrioridade()" (ngModelChange)="filtroPrioridade.set($event)" aria-label="Filtrar prioridade">
          <option value="Todas">Todas prioridades</option>
          <option value="Urgente">Urgente</option>
          <option value="Alta">Alta</option>
          <option value="Media">Media</option>
          <option value="Baixa">Baixa</option>
        </select>

        <select class="kairo-select" [ngModel]="filtroEtiquetaId()" (ngModelChange)="filtroEtiquetaId.set($event)" aria-label="Filtrar etiqueta">
          <option value="">Todas etiquetas</option>
          @for (et of estado.etiquetasDoEspaco(); track et.id) {
            <option [value]="et.id">{{ et.nome }}</option>
          }
        </select>

        <select class="kairo-select" [ngModel]="ordenacao()" (ngModelChange)="ordenacao.set($event)" aria-label="Ordenar tarefas">
          <option value="prazo">Ordenar: Prazo</option>
          <option value="prioridade">Ordenar: Prioridade</option>
          <option value="titulo">Ordenar: Titulo</option>
          <option value="atualizacao">Ordenar: Recentes</option>
        </select>
      </section>

      <!-- Lista de tarefas -->
      @if (tarefasFiltradas().length === 0) {
        <div class="kairo-card estado-vazio">
          <p class="kairo-texto-suave">Nenhuma tarefa encontrada para os filtros selecionados.</p>
          <button type="button" class="kairo-btn kairo-btn-primario" (click)="abrirNovaTarefa()">Criar primeira tarefa</button>
        </div>
      } @else {
        <ul class="lista-tarefas">
          @for (tarefa of tarefasFiltradas(); track tarefa.id) {
            <li class="kairo-card item-tarefa" [class.concluida]="tarefa.situacao === 'Concluida'">
              <div class="tarefa-principal">
                <button
                  type="button"
                  class="btn-check"
                  [class.marcado]="tarefa.situacao === 'Concluida'"
                  (click)="alternarConclusao(tarefa)"
                  [attr.aria-label]="tarefa.situacao === 'Concluida' ? 'Reabrir tarefa' : 'Concluir tarefa'"
                >
                  {{ tarefa.situacao === 'Concluida' ? '✓' : '' }}
                </button>

                <div class="tarefa-conteudo">
                  <div class="tarefa-linha-titulo">
                    <strong class="tarefa-titulo">{{ tarefa.titulo }}</strong>
                    <span class="kairo-badge" [class]="classePrioridade(tarefa.prioridade)">
                      {{ tarefa.prioridade }}
                    </span>
                  </div>

                  @if (tarefa.descricao) {
                    <p class="tarefa-descricao">{{ tarefa.descricao }}</p>
                  }

                  <div class="tarefa-meta">
                    @if (tarefa.dataDePrazo) {
                      <span class="kairo-badge" [class]="ehAtrasada(tarefa) ? 'kairo-badge-erro' : 'kairo-badge-info'">
                        Prazo: {{ tarefa.prazoTemHorario ? formatarDataHora(tarefa.dataDePrazo) : formatarData(tarefa.dataDePrazo) }}
                      </span>
                    }
                    @for (etiqueta of obterEtiquetasDaTarefa(tarefa); track etiqueta.id) {
                      <span class="kairo-badge chip-etiqueta" [style.border-color]="etiqueta.cor" [style.color]="etiqueta.cor">
                        {{ etiqueta.nome }}
                      </span>
                    }
                  </div>
                </div>
              </div>

              <div class="tarefa-acoes">
                <button type="button" class="kairo-btn kairo-btn-compacto" (click)="abrirEdicao(tarefa)">Editar</button>
                <button type="button" class="kairo-btn kairo-btn-compacto kairo-btn-perigo" (click)="excluir(tarefa)">Excluir</button>
              </div>
            </li>
          }
        </ul>
      }
    </div>

    <!-- Modal Criar / Editar Tarefa -->
    @if (exibirModalTarefa()) {
      <div class="kairo-modal-backdrop" role="dialog" aria-modal="true" aria-labelledby="modal-tarefa-titulo">
        <div class="kairo-modal-painel superficie-regional">
          <h2 id="modal-tarefa-titulo">{{ tarefaEditando() ? 'Editar tarefa' : 'Nova tarefa' }}</h2>

          @if (erroFormulario()) {
            <div class="kairo-alerta kairo-alerta-erro" role="alert">{{ erroFormulario() }}</div>
          }

          <form (ngSubmit)="salvarTarefa()">
            <div class="kairo-campo">
              <label for="t-titulo">Titulo *</label>
              <input id="t-titulo" name="titulo" class="kairo-input" required [(ngModel)]="formTitulo" />
            </div>

            <div class="kairo-campo">
              <label for="t-desc">Descricao</label>
              <textarea id="t-desc" name="descricao" class="kairo-textarea" [(ngModel)]="formDescricao"></textarea>
            </div>

            <div class="grade-dupla">
              <div class="kairo-campo">
                <label for="t-prioridade">Prioridade</label>
                <select id="t-prioridade" name="prioridade" class="kairo-select" [(ngModel)]="formPrioridade">
                  <option value="Baixa">Baixa</option>
                  <option value="Media">Media</option>
                  <option value="Alta">Alta</option>
                  <option value="Urgente">Urgente</option>
                </select>
              </div>

              <div class="kairo-campo">
                <label for="t-situacao">Situacao</label>
                <select id="t-situacao" name="situacao" class="kairo-select" [(ngModel)]="formSituacao">
                  <option value="Pendente">Pendente</option>
                  <option value="EmAndamento">Em andamento</option>
                  <option value="Concluida">Concluida</option>
                </select>
              </div>
            </div>

            <div class="kairo-campo">
              <label class="checkbox-linha">
                <input type="checkbox" name="prazoTemHorario" [(ngModel)]="formPrazoTemHorario" />
                Definir horario especifico para o prazo
              </label>
              <input
                [type]="formPrazoTemHorario ? 'datetime-local' : 'date'"
                name="prazo"
                class="kairo-input"
                [(ngModel)]="formPrazo"
                aria-label="Data de prazo"
              />
            </div>

            @if (estado.etiquetasDoEspaco().length > 0) {
              <div class="kairo-campo">
                <label>Etiquetas</label>
                <div class="grade-etiquetas">
                  @for (et of estado.etiquetasDoEspaco(); track et.id) {
                    <label class="chip-selecionavel">
                      <input
                        type="checkbox"
                        [checked]="formEtiquetasIds.includes(et.id)"
                        (change)="alternarEtiquetaNoForm(et.id)"
                      />
                      <span>{{ et.nome }}</span>
                    </label>
                  }
                </div>
              </div>
            }

            <!-- Lembrete rapido para a tarefa em edicao -->
            @if (tarefaEditando(); as atual) {
              <div class="bloco-lembrete-inline">
                <strong>Adicionar lembrete para esta tarefa</strong>
                <div class="linha-lembrete-inline">
                  <input
                    type="datetime-local"
                    name="lembreteData"
                    class="kairo-input"
                    [(ngModel)]="novoLembreteData"
                    aria-label="Data e hora do lembrete"
                  />
                  <button
                    type="button"
                    class="kairo-btn kairo-btn-compacto"
                    [disabled]="!novoLembreteData"
                    (click)="criarLembreteParaTarefa(atual)"
                  >
                    + Lembrete
                  </button>
                </div>
              </div>

              <kairo-painel-anexos tipoAlvo="Tarefa" [alvoId]="atual.id"></kairo-painel-anexos>
            }

            <div class="acoes-modal">
              <button type="button" class="kairo-btn" (click)="exibirModalTarefa.set(false)">Cancelar</button>
              <button type="submit" class="kairo-btn kairo-btn-primario">Salvar</button>
            </div>
          </form>
        </div>
      </div>
    }

    <!-- Modal Etiquetas -->
    @if (exibirModalEtiquetas()) {
      <div class="kairo-modal-backdrop" role="dialog" aria-modal="true" aria-labelledby="modal-etiquetas-titulo">
        <div class="kairo-modal-painel superficie-regional">
          <h2 id="modal-etiquetas-titulo">Etiquetas do espaco</h2>

          <form class="linha-nova-etiqueta" (ngSubmit)="criarEtiqueta()">
            <input
              type="text"
              name="novaEtiquetaNome"
              class="kairo-input"
              [(ngModel)]="novaEtiquetaNome"
              placeholder="Nome da etiqueta (ex: Provas, Projeto)"
            />
            <input type="color" name="novaEtiquetaCor" [(ngModel)]="novaEtiquetaCor" aria-label="Cor da etiqueta" class="input-cor" />
            <button type="submit" class="kairo-btn kairo-btn-primario" [disabled]="!novaEtiquetaNome.trim()">Criar</button>
          </form>

          <ul class="lista-etiquetas-modal">
            @for (et of estado.etiquetasDoEspaco(); track et.id) {
              <li class="item-etiqueta-modal">
                <span class="kairo-badge" [style.border-color]="et.cor" [style.color]="et.cor">{{ et.nome }}</span>
                <button type="button" class="kairo-btn kairo-btn-compacto kairo-btn-perigo" (click)="excluirEtiqueta(et)">
                  Excluir
                </button>
              </li>
            }
          </ul>

          <div class="acoes-modal">
            <button type="button" class="kairo-btn" (click)="exibirModalEtiquetas.set(false)">Fechar</button>
          </div>
        </div>
      </div>
    }
  `,
  styles: `
    .acoes-topo {
      display: flex;
      gap: var(--espaco-2);
      flex-wrap: wrap;
    }
    .barra-filtros {
      display: grid;
      grid-template-columns: 1fr;
      gap: var(--espaco-2);
      margin-bottom: var(--espaco-4);
    }
    .lista-tarefas {
      list-style: none;
      margin: 0;
      padding: 0;
      display: flex;
      flex-direction: column;
      gap: var(--espaco-3);
    }
    .item-tarefa {
      display: flex;
      flex-direction: column;
      gap: var(--espaco-3);
    }
    .item-tarefa.concluida .tarefa-titulo {
      text-decoration: line-through;
      color: var(--cor-texto-secundario);
    }
    .tarefa-principal {
      display: flex;
      align-items: flex-start;
      gap: var(--espaco-3);
    }
    .btn-check {
      width: 28px;
      height: 28px;
      margin-top: 2px;
      border-radius: 50%;
      border: 2px solid var(--cor-destaque);
      background: transparent;
      color: var(--cor-destaque-contraste);
      font-weight: 700;
      cursor: pointer;
      flex-shrink: 0;
    }
    .btn-check.marcado {
      background: var(--cor-sucesso);
      border-color: var(--cor-sucesso);
    }
    .tarefa-conteudo {
      flex: 1;
      min-width: 0;
    }
    .tarefa-linha-titulo {
      display: flex;
      align-items: center;
      gap: var(--espaco-2);
      flex-wrap: wrap;
    }
    .tarefa-descricao {
      margin: 0.35rem 0;
      color: var(--cor-texto-secundario);
      font-size: 0.9rem;
    }
    .tarefa-meta {
      display: flex;
      flex-wrap: wrap;
      gap: var(--espaco-2);
      margin-top: var(--espaco-2);
    }
    .chip-etiqueta {
      background: transparent;
      border-width: 1px;
    }
    .tarefa-acoes {
      display: flex;
      justify-content: flex-end;
      gap: var(--espaco-2);
    }
    .estado-vazio {
      text-align: center;
      padding: var(--espaco-8);
    }
    .grade-dupla {
      display: grid;
      grid-template-columns: 1fr;
      gap: var(--espaco-3);
    }
    .checkbox-linha {
      display: flex;
      align-items: center;
      gap: var(--espaco-2);
      margin-bottom: var(--espaco-2);
    }
    .grade-etiquetas {
      display: flex;
      flex-wrap: wrap;
      gap: var(--espaco-2);
    }
    .chip-selecionavel {
      display: inline-flex;
      align-items: center;
      gap: 0.35rem;
      padding: 0.35rem 0.65rem;
      border: 1px solid var(--cor-borda);
      border-radius: var(--raio-pill);
      cursor: pointer;
    }
    .bloco-lembrete-inline {
      margin-top: var(--espaco-3);
      padding-top: var(--espaco-3);
      border-top: 1px solid var(--cor-borda);
    }
    .linha-lembrete-inline {
      display: flex;
      gap: var(--espaco-2);
      margin-top: var(--espaco-2);
      flex-wrap: wrap;
    }
    .linha-lembrete-inline .kairo-input { flex: 1; min-width: 180px; }
    .linha-nova-etiqueta {
      display: flex;
      gap: var(--espaco-2);
      margin-bottom: var(--espaco-4);
      flex-wrap: wrap;
    }
    .linha-nova-etiqueta .kairo-input { flex: 1; min-width: 160px; }
    .input-cor {
      width: 48px;
      height: 44px;
      border: 1px solid var(--cor-borda);
      border-radius: var(--raio-sm);
      background: var(--cor-superficie-campo);
    }
    .lista-etiquetas-modal {
      list-style: none;
      padding: 0;
      margin: 0;
      display: flex;
      flex-direction: column;
      gap: var(--espaco-2);
    }
    .item-etiqueta-modal {
      display: flex;
      align-items: center;
      justify-content: space-between;
      padding: var(--espaco-2) 0;
      border-bottom: 1px solid var(--cor-borda);
    }
    .acoes-modal {
      display: flex;
      justify-content: flex-end;
      gap: var(--espaco-2);
      margin-top: var(--espaco-4);
    }

    @media (min-width: 768px) {
      .barra-filtros {
        grid-template-columns: 2fr repeat(4, 1fr);
      }
      .grade-dupla {
        grid-template-columns: repeat(2, 1fr);
      }
      .item-tarefa {
        flex-direction: row;
        align-items: center;
        justify-content: space-between;
      }
    }
  `
})
export class TarefasPage {
  readonly estado = inject(EstadoKairoService);

  readonly busca = signal('');
  readonly filtroSituacao = signal<string>('Todas');
  readonly filtroPrioridade = signal<string>('Todas');
  readonly filtroEtiquetaId = signal<string>('');
  readonly ordenacao = signal<'prazo' | 'prioridade' | 'titulo' | 'atualizacao'>('prazo');

  readonly exibirModalTarefa = signal(false);
  readonly exibirModalEtiquetas = signal(false);
  readonly tarefaEditando = signal<Tarefa | null>(null);
  readonly erroFormulario = signal<string | null>(null);

  formTitulo = '';
  formDescricao = '';
  formPrioridade: PrioridadeTarefa = 'Media';
  formSituacao: SituacaoTarefa = 'Pendente';
  formPrazo = '';
  formPrazoTemHorario = false;
  formEtiquetasIds: string[] = [];
  novoLembreteData = '';

  novaEtiquetaNome = '';
  novaEtiquetaCor = '#0F766E';

  private readonly pesoPrioridade: Record<PrioridadeTarefa, number> = {
    Urgente: 4,
    Alta: 3,
    Media: 2,
    Baixa: 1
  };

  readonly tarefasFiltradas = computed(() => {
    const termo = this.busca().trim().toLowerCase();
    const sit = this.filtroSituacao();
    const prio = this.filtroPrioridade();
    const etId = this.filtroEtiquetaId();
    const ord = this.ordenacao();

    return this.estado
      .tarefasDoEspaco()
      .filter((t) => {
        if (sit === 'Abertas' && t.situacao === 'Concluida') return false;
        if (sit !== 'Todas' && sit !== 'Abertas' && t.situacao !== sit) return false;
        if (prio !== 'Todas' && t.prioridade !== prio) return false;
        if (etId && !t.etiquetasIds.includes(etId)) return false;
        if (termo) {
          const bateTitulo = t.titulo.toLowerCase().includes(termo);
          const bateDesc = (t.descricao ?? '').toLowerCase().includes(termo);
          if (!bateTitulo && !bateDesc) return false;
        }
        return true;
      })
      .sort((a, b) => {
        if (ord === 'prioridade') return this.pesoPrioridade[b.prioridade] - this.pesoPrioridade[a.prioridade];
        if (ord === 'titulo') return a.titulo.localeCompare(b.titulo);
        if (ord === 'atualizacao') return b.dataDeAtualizacao.localeCompare(a.dataDeAtualizacao);
        if (!a.dataDePrazo && !b.dataDePrazo) return 0;
        if (!a.dataDePrazo) return 1;
        if (!b.dataDePrazo) return -1;
        return a.dataDePrazo.localeCompare(b.dataDePrazo);
      });
  });

  formatarData = formatarDataCurta;
  formatarDataHora = formatarDataHora;

  classePrioridade(p: PrioridadeTarefa): string {
    if (p === 'Urgente') return 'kairo-badge-erro';
    if (p === 'Alta') return 'kairo-badge-alerta';
    if (p === 'Media') return 'kairo-badge-info';
    return 'kairo-badge-sucesso';
  }

  ehAtrasada(t: Tarefa): boolean {
    return t.situacao !== 'Concluida' && !!t.dataDePrazo && new Date(t.dataDePrazo).getTime() < Date.now();
  }

  obterEtiquetasDaTarefa(tarefa: Tarefa): Etiqueta[] {
    const mapa = new Map(this.estado.etiquetasDoEspaco().map((e) => [e.id, e]));
    return tarefa.etiquetasIds.map((id) => mapa.get(id)).filter((e): e is Etiqueta => !!e);
  }

  abrirNovaTarefa(): void {
    this.tarefaEditando.set(null);
    this.erroFormulario.set(null);
    this.formTitulo = '';
    this.formDescricao = '';
    this.formPrioridade = 'Media';
    this.formSituacao = 'Pendente';
    this.formPrazo = '';
    this.formPrazoTemHorario = false;
    this.formEtiquetasIds = [];
    this.novoLembreteData = '';
    this.exibirModalTarefa.set(true);
  }

  abrirEdicao(tarefa: Tarefa): void {
    this.tarefaEditando.set(tarefa);
    this.erroFormulario.set(null);
    this.formTitulo = tarefa.titulo;
    this.formDescricao = tarefa.descricao ?? '';
    this.formPrioridade = tarefa.prioridade;
    this.formSituacao = tarefa.situacao;
    this.formPrazoTemHorario = tarefa.prazoTemHorario;
    this.formPrazo = tarefa.dataDePrazo
      ? tarefa.prazoTemHorario
        ? paraInputDateTimeLocal(tarefa.dataDePrazo)
        : paraInputDate(tarefa.dataDePrazo)
      : '';
    this.formEtiquetasIds = [...tarefa.etiquetasIds];
    this.novoLembreteData = '';
    this.exibirModalTarefa.set(true);
  }

  alternarEtiquetaNoForm(id: string): void {
    if (this.formEtiquetasIds.includes(id)) {
      this.formEtiquetasIds = this.formEtiquetasIds.filter((x) => x !== id);
    } else {
      this.formEtiquetasIds = [...this.formEtiquetasIds, id];
    }
  }

  async salvarTarefa(): Promise<void> {
    this.erroFormulario.set(null);
    if (!this.formTitulo.trim()) {
      this.erroFormulario.set('O titulo da tarefa e obrigatorio.');
      return;
    }

    const prazoIso = this.formPrazo
      ? this.formPrazoTemHorario
        ? new Date(this.formPrazo).toISOString()
        : new Date(`${this.formPrazo}T23:59:00`).toISOString()
      : null;

    const atual = this.tarefaEditando();
    if (!atual) {
      await this.estado.criarTarefaAsync({
        titulo: this.formTitulo,
        descricao: this.formDescricao,
        prioridade: this.formPrioridade,
        dataDePrazo: prazoIso,
        prazoTemHorario: this.formPrazoTemHorario,
        etiquetasIds: this.formEtiquetasIds
      });
    } else {
      await this.estado.atualizarTarefaAsync(atual, {
        titulo: this.formTitulo.trim(),
        descricao: this.formDescricao.trim() || null,
        prioridade: this.formPrioridade,
        situacao: this.formSituacao,
        dataDePrazo: prazoIso,
        prazoTemHorario: Boolean(prazoIso && this.formPrazoTemHorario),
        etiquetasIds: this.formEtiquetasIds
      });
    }

    this.exibirModalTarefa.set(false);
  }

  async alternarConclusao(tarefa: Tarefa): Promise<void> {
    await this.estado.alternarConclusaoTarefaAsync(tarefa);
  }

  async excluir(tarefa: Tarefa): Promise<void> {
    await this.estado.excluirTarefaAsync(tarefa);
  }

  async criarLembreteParaTarefa(tarefa: Tarefa): Promise<void> {
    if (!this.novoLembreteData) return;
    await this.estado.criarLembreteAsync({
      tipoAlvo: 'Tarefa',
      alvoId: tarefa.id,
      titulo: `Tarefa: ${tarefa.titulo}`,
      dataHoraDisparo: new Date(this.novoLembreteData).toISOString(),
      canal: 'Local'
    });
    this.novoLembreteData = '';
  }

  async criarEtiqueta(): Promise<void> {
    if (!this.novaEtiquetaNome.trim()) return;
    await this.estado.criarEtiquetaAsync(this.novaEtiquetaNome, this.novaEtiquetaCor);
    this.novaEtiquetaNome = '';
  }

  async excluirEtiqueta(et: Etiqueta): Promise<void> {
    await this.estado.excluirEtiquetaAsync(et);
  }
}
