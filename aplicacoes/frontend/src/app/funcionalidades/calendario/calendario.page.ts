import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PainelAnexosComponent } from '../../compartilhado/componentes/painel-anexos.component';
import { Compromisso, Tarefa } from '../../compartilhado/modelos/modelos-dominio';
import {
  chaveDiaLocal,
  formatarDataHora,
  paraInputDate,
  paraInputDateTimeLocal
} from '../../compartilhado/utilitarios/utilitarios';
import { EstadoKairoService } from '../../nucleo/configuracao/estado-kairo.service';

interface CelulaDia {
  data: Date;
  chave: string;
  doMesAtual: boolean;
  ehHoje: boolean;
  qtdItens: number;
}

@Component({
  selector: 'kairo-calendario-page',
  standalone: true,
  imports: [CommonModule, FormsModule, PainelAnexosComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="kairo-pagina">
      <div class="kairo-cabecalho-pagina">
        <div>
          <h1>Calendario e Compromissos</h1>
          <p class="kairo-texto-suave">{{ rotuloMesAno() }}</p>
        </div>

        <div class="controles-mes">
          <button type="button" class="kairo-btn kairo-btn-compacto" (click)="mudarMes(-1)" aria-label="Mes anterior">‹</button>
          <button type="button" class="kairo-btn kairo-btn-compacto" (click)="irParaHoje()">Hoje</button>
          <button type="button" class="kairo-btn kairo-btn-compacto" (click)="mudarMes(1)" aria-label="Proximo mes">›</button>
          <button type="button" class="kairo-btn kairo-btn-primario" (click)="abrirNovoCompromisso()">+ Compromisso</button>
        </div>
      </div>

      <div class="layout-calendario">
        <!-- Grade mensal compacta no mobile e ampla no Desktop -->
        <section class="kairo-card grade-mes-card" aria-label="Grade mensal">
          <div class="cabecalho-semana">
            <span>Dom</span><span>Seg</span><span>Ter</span><span>Qua</span><span>Qui</span><span>Sex</span><span>Sab</span>
          </div>

          <div class="grade-dias">
            @for (cel of celulasDoMes(); track cel.chave) {
              <button
                type="button"
                class="celula-dia"
                [class.fora-mes]="!cel.doMesAtual"
                [class.hoje]="cel.ehHoje"
                [class.selecionado]="diaSelecionadoChave() === cel.chave"
                (click)="diaSelecionadoChave.set(cel.chave)"
              >
                <span class="num-dia">{{ cel.data.getDate() }}</span>
                @if (cel.qtdItens > 0) {
                  <span class="indicador-itens">{{ cel.qtdItens }}</span>
                }
              </button>
            }
          </div>
        </section>

        <!-- Agenda do dia selecionado (tarefas com prazo + compromissos) -->
        <section class="kairo-card agenda-dia" aria-labelledby="titulo-agenda-dia">
          <div class="topo-agenda-dia">
            <h2 id="titulo-agenda-dia">Agenda de {{ formatarDiaSelecionado() }}</h2>
            <button type="button" class="kairo-btn kairo-btn-compacto" (click)="abrirNovoCompromisso()">+ Agendar</button>
          </div>

          <h3>Compromissos ({{ compromissosDoDia().length }})</h3>
          @if (compromissosDoDia().length === 0) {
            <p class="kairo-texto-suave">Nenhum compromisso neste dia.</p>
          } @else {
            <ul class="lista-agenda">
              @for (comp of compromissosDoDia(); track comp.id) {
                <li class="item-agenda">
                  <div class="info-agenda">
                    <strong>{{ comp.titulo }}</strong>
                    <span class="kairo-texto-suave">
                      @if (comp.diaInteiro) {
                        Dia inteiro
                      } @else {
                        {{ formatarHora(comp.dataDeInicio) }} – {{ formatarHora(comp.dataDeFim) }}
                      }
                      @if (comp.local) {
                        • {{ comp.local }}
                      }
                    </span>
                  </div>
                  <div class="acoes-agenda">
                    <button type="button" class="kairo-btn kairo-btn-compacto" (click)="abrirEdicaoCompromisso(comp)">Editar</button>
                    <button type="button" class="kairo-btn kairo-btn-compacto kairo-btn-perigo" (click)="excluirCompromisso(comp)">Excluir</button>
                  </div>
                </li>
              }
            </ul>
          }

          <h3 class="titulo-subsecao">Tarefas com prazo ({{ tarefasDoDia().length }})</h3>
          @if (tarefasDoDia().length === 0) {
            <p class="kairo-texto-suave">Nenhuma tarefa com prazo neste dia.</p>
          } @else {
            <ul class="lista-agenda">
              @for (tarefa of tarefasDoDia(); track tarefa.id) {
                <li class="item-agenda">
                  <div class="info-agenda">
                    <strong [class.riscado]="tarefa.situacao === 'Concluida'">{{ tarefa.titulo }}</strong>
                    <span class="kairo-texto-suave">
                      Prioridade: {{ tarefa.prioridade }} • {{ tarefa.situacao }}
                    </span>
                  </div>
                  <button type="button" class="kairo-btn kairo-btn-compacto" (click)="alternarTarefa(tarefa)">
                    {{ tarefa.situacao === 'Concluida' ? 'Reabrir' : 'Concluir' }}
                  </button>
                </li>
              }
            </ul>
          }
        </section>
      </div>
    </div>

    <!-- Modal Criar / Editar Compromisso -->
    @if (exibirModal()) {
      <div class="kairo-modal-backdrop" role="dialog" aria-modal="true" aria-labelledby="titulo-modal-comp">
        <div class="kairo-modal-painel superficie-regional">
          <h2 id="titulo-modal-comp">{{ editando() ? 'Editar compromisso' : 'Novo compromisso' }}</h2>

          @if (erro()) {
            <div class="kairo-alerta kairo-alerta-erro" role="alert">{{ erro() }}</div>
          }

          <form (ngSubmit)="salvarCompromisso()">
            <div class="kairo-campo">
              <label for="comp-titulo">Titulo *</label>
              <input id="comp-titulo" name="titulo" class="kairo-input" required [(ngModel)]="formTitulo" />
            </div>

            <div class="kairo-campo">
              <label class="checkbox-linha">
                <input type="checkbox" name="diaInteiro" [(ngModel)]="formDiaInteiro" />
                Compromisso de dia inteiro
              </label>
            </div>

            <div class="grade-dupla">
              <div class="kairo-campo">
                <label for="comp-ini">Inicio *</label>
                <input
                  id="comp-ini"
                  name="inicio"
                  [type]="formDiaInteiro ? 'date' : 'datetime-local'"
                  class="kairo-input"
                  required
                  [(ngModel)]="formInicio"
                />
              </div>

              <div class="kairo-campo">
                <label for="comp-fim">Termino *</label>
                <input
                  id="comp-fim"
                  name="fim"
                  [type]="formDiaInteiro ? 'date' : 'datetime-local'"
                  class="kairo-input"
                  required
                  [(ngModel)]="formFim"
                />
              </div>
            </div>

            <div class="kairo-campo">
              <label for="comp-local">Local</label>
              <input id="comp-local" name="local" class="kairo-input" [(ngModel)]="formLocal" placeholder="Sala, link ou endereco" />
            </div>

            <div class="kairo-campo">
              <label for="comp-desc">Descricao</label>
              <textarea id="comp-desc" name="descricao" class="kairo-textarea" [(ngModel)]="formDescricao"></textarea>
            </div>

            @if (editando(); as atual) {
              <div class="bloco-lembrete-inline">
                <strong>Adicionar lembrete</strong>
                <div class="linha-lembrete">
                  <input type="datetime-local" name="lembreteComp" class="kairo-input" [(ngModel)]="lembreteData" />
                  <button
                    type="button"
                    class="kairo-btn kairo-btn-compacto"
                    [disabled]="!lembreteData"
                    (click)="criarLembreteCompromisso(atual)"
                  >
                    + Lembrete
                  </button>
                </div>
              </div>

              <kairo-painel-anexos tipoAlvo="Compromisso" [alvoId]="atual.id"></kairo-painel-anexos>
            }

            <div class="acoes-modal">
              <button type="button" class="kairo-btn" (click)="exibirModal.set(false)">Cancelar</button>
              <button type="submit" class="kairo-btn kairo-btn-primario">Salvar</button>
            </div>
          </form>
        </div>
      </div>
    }
  `,
  styles: `
    .controles-mes {
      display: flex;
      gap: var(--espaco-2);
      flex-wrap: wrap;
      align-items: center;
    }
    .layout-calendario {
      display: grid;
      grid-template-columns: 1fr;
      gap: var(--espaco-4);
    }
    .cabecalho-semana {
      display: grid;
      grid-template-columns: repeat(7, 1fr);
      text-align: center;
      font-size: 0.78rem;
      font-weight: 700;
      color: var(--cor-texto-secundario);
      margin-bottom: var(--espaco-2);
    }
    .grade-dias {
      display: grid;
      grid-template-columns: repeat(7, 1fr);
      gap: 0.25rem;
    }
    .celula-dia {
      min-height: 48px;
      padding: 0.3rem;
      border-radius: var(--raio-sm);
      border: 1px solid var(--cor-borda);
      background: var(--cor-superficie-elevada);
      color: var(--cor-texto-principal);
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: space-between;
      cursor: pointer;
    }
    .celula-dia.fora-mes {
      opacity: 0.45;
    }
    .celula-dia.hoje {
      border-color: var(--cor-destaque);
    }
    .celula-dia.selecionado {
      background: var(--cor-destaque);
      border-color: var(--cor-destaque);
      color: var(--cor-destaque-contraste);
    }
    .num-dia {
      font-size: 0.85rem;
      font-weight: 700;
    }
    .indicador-itens {
      font-size: 0.7rem;
      font-weight: 700;
      padding: 0.05rem 0.4rem;
      border-radius: var(--raio-pill);
      background: var(--cor-secundaria-suave);
    }
    .celula-dia.selecionado .indicador-itens {
      background: rgba(255, 255, 255, 0.25);
      color: #ffffff;
    }
    .topo-agenda-dia {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: var(--espaco-2);
      margin-bottom: var(--espaco-3);
    }
    .topo-agenda-dia h2 {
      margin: 0;
      font-size: 1.15rem;
    }
    .agenda-dia h3 {
      margin: 0 0 var(--espaco-2);
      font-size: 0.95rem;
    }
    .titulo-subsecao {
      margin-top: var(--espaco-5) !important;
    }
    .lista-agenda {
      list-style: none;
      padding: 0;
      margin: 0;
      display: flex;
      flex-direction: column;
      gap: var(--espaco-2);
    }
    .item-agenda {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: var(--espaco-2);
      flex-wrap: wrap;
      padding: var(--espaco-3);
      border-radius: var(--raio-sm);
      border: 1px solid var(--cor-borda);
      background: var(--cor-superficie-elevada);
    }
    .info-agenda {
      display: flex;
      flex-direction: column;
      gap: 0.15rem;
      min-width: 0;
    }
    .acoes-agenda {
      display: flex;
      gap: var(--espaco-2);
    }
    .riscado {
      text-decoration: line-through;
      color: var(--cor-texto-secundario);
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
    }
    .bloco-lembrete-inline {
      margin-top: var(--espaco-3);
      padding-top: var(--espaco-3);
      border-top: 1px solid var(--cor-borda);
    }
    .linha-lembrete {
      display: flex;
      gap: var(--espaco-2);
      margin-top: var(--espaco-2);
      flex-wrap: wrap;
    }
    .linha-lembrete .kairo-input { flex: 1; min-width: 180px; }
    .acoes-modal {
      display: flex;
      justify-content: flex-end;
      gap: var(--espaco-2);
      margin-top: var(--espaco-4);
    }

    @media (min-width: 960px) {
      .layout-calendario {
        grid-template-columns: 1.25fr 1fr;
        align-items: start;
      }
      .celula-dia {
        min-height: 76px;
        align-items: flex-start;
        padding: 0.45rem;
      }
      .grade-dupla {
        grid-template-columns: repeat(2, 1fr);
      }
    }
  `
})
export class CalendarioPage {
  readonly estado = inject(EstadoKairoService);

  private readonly _hoje = new Date();
  readonly mesReferencia = signal(new Date(this._hoje.getFullYear(), this._hoje.getMonth(), 1));
  readonly diaSelecionadoChave = signal(chaveDiaLocal(this._hoje));

  readonly exibirModal = signal(false);
  readonly editando = signal<Compromisso | null>(null);
  readonly erro = signal<string | null>(null);

  formTitulo = '';
  formDescricao = '';
  formLocal = '';
  formDiaInteiro = false;
  formInicio = '';
  formFim = '';
  lembreteData = '';

  readonly rotuloMesAno = computed(() =>
    new Intl.DateTimeFormat('pt-BR', { month: 'long', year: 'numeric' }).format(this.mesReferencia())
  );

  readonly celulasDoMes = computed<CelulaDia[]>(() => {
    const ref = this.mesReferencia();
    const primeiroDia = new Date(ref.getFullYear(), ref.getMonth(), 1);
    const inicioGrade = new Date(primeiroDia);
    inicioGrade.setDate(primeiroDia.getDate() - primeiroDia.getDay());

    const hojeChave = chaveDiaLocal(new Date());
    const tarefas = this.estado.tarefasDoEspaco();
    const compromissos = this.estado.compromissosDoEspaco();

    const celulas: CelulaDia[] = [];
    for (let i = 0; i < 42; i++) {
      const data = new Date(inicioGrade);
      data.setDate(inicioGrade.getDate() + i);
      const chave = chaveDiaLocal(data);

      const qtdTarefas = tarefas.filter((t) => t.dataDePrazo && chaveDiaLocal(new Date(t.dataDePrazo)) === chave).length;
      const qtdComp = compromissos.filter((c) => {
        const ini = chaveDiaLocal(new Date(c.dataDeInicio));
        const fim = chaveDiaLocal(new Date(c.dataDeFim));
        return chave >= ini && chave <= fim;
      }).length;

      celulas.push({
        data,
        chave,
        doMesAtual: data.getMonth() === ref.getMonth(),
        ehHoje: chave === hojeChave,
        qtdItens: qtdTarefas + qtdComp
      });
    }
    return celulas;
  });

  readonly compromissosDoDia = computed(() => {
    const chave = this.diaSelecionadoChave();
    return this.estado.compromissosDoEspaco().filter((c) => {
      const ini = chaveDiaLocal(new Date(c.dataDeInicio));
      const fim = chaveDiaLocal(new Date(c.dataDeFim));
      return chave >= ini && chave <= fim;
    });
  });

  readonly tarefasDoDia = computed(() => {
    const chave = this.diaSelecionadoChave();
    return this.estado
      .tarefasDoEspaco()
      .filter((t) => t.dataDePrazo && chaveDiaLocal(new Date(t.dataDePrazo)) === chave);
  });

  formatarDataHora = formatarDataHora;

  formatarHora(iso: string): string {
    return new Intl.DateTimeFormat('pt-BR', { hour: '2-digit', minute: '2-digit' }).format(new Date(iso));
  }

  formatarDiaSelecionado(): string {
    const [ano, mes, dia] = this.diaSelecionadoChave().split('-').map(Number);
    return new Intl.DateTimeFormat('pt-BR', { day: '2-digit', month: 'long', year: 'numeric' }).format(
      new Date(ano, mes - 1, dia)
    );
  }

  mudarMes(delta: number): void {
    const atual = this.mesReferencia();
    this.mesReferencia.set(new Date(atual.getFullYear(), atual.getMonth() + delta, 1));
  }

  irParaHoje(): void {
    const agora = new Date();
    this.mesReferencia.set(new Date(agora.getFullYear(), agora.getMonth(), 1));
    this.diaSelecionadoChave.set(chaveDiaLocal(agora));
  }

  abrirNovoCompromisso(): void {
    this.editando.set(null);
    this.erro.set(null);
    const dia = this.diaSelecionadoChave();
    this.formTitulo = '';
    this.formDescricao = '';
    this.formLocal = '';
    this.formDiaInteiro = false;
    this.formInicio = `${dia}T09:00`;
    this.formFim = `${dia}T10:00`;
    this.lembreteData = '';
    this.exibirModal.set(true);
  }

  abrirEdicaoCompromisso(comp: Compromisso): void {
    this.editando.set(comp);
    this.erro.set(null);
    this.formTitulo = comp.titulo;
    this.formDescricao = comp.descricao ?? '';
    this.formLocal = comp.local ?? '';
    this.formDiaInteiro = comp.diaInteiro;
    this.formInicio = comp.diaInteiro ? paraInputDate(comp.dataDeInicio) : paraInputDateTimeLocal(comp.dataDeInicio);
    this.formFim = comp.diaInteiro ? paraInputDate(comp.dataDeFim) : paraInputDateTimeLocal(comp.dataDeFim);
    this.lembreteData = '';
    this.exibirModal.set(true);
  }

  async salvarCompromisso(): Promise<void> {
    this.erro.set(null);
    if (!this.formTitulo.trim()) {
      this.erro.set('Informe o titulo do compromisso.');
      return;
    }

    const inicioIso = this.formDiaInteiro
      ? new Date(`${this.formInicio}T00:00:00`).toISOString()
      : new Date(this.formInicio).toISOString();

    const fimIso = this.formDiaInteiro
      ? new Date(`${this.formFim}T23:59:59`).toISOString()
      : new Date(this.formFim).toISOString();

    if (new Date(fimIso).getTime() < new Date(inicioIso).getTime()) {
      this.erro.set('A data/horario de termino nao pode ser anterior ao inicio.');
      return;
    }

    const atual = this.editando();
    if (!atual) {
      await this.estado.criarCompromissoAsync({
        titulo: this.formTitulo,
        descricao: this.formDescricao,
        dataDeInicio: inicioIso,
        dataDeFim: fimIso,
        diaInteiro: this.formDiaInteiro,
        local: this.formLocal
      });
    } else {
      await this.estado.atualizarCompromissoAsync(atual, {
        titulo: this.formTitulo.trim(),
        descricao: this.formDescricao.trim() || null,
        dataDeInicio: inicioIso,
        dataDeFim: fimIso,
        diaInteiro: this.formDiaInteiro,
        local: this.formLocal.trim() || null
      });
    }

    this.exibirModal.set(false);
  }

  async excluirCompromisso(comp: Compromisso): Promise<void> {
    await this.estado.excluirCompromissoAsync(comp);
  }

  async alternarTarefa(tarefa: Tarefa): Promise<void> {
    await this.estado.alternarConclusaoTarefaAsync(tarefa);
  }

  async criarLembreteCompromisso(comp: Compromisso): Promise<void> {
    if (!this.lembreteData) return;
    await this.estado.criarLembreteAsync({
      tipoAlvo: 'Compromisso',
      alvoId: comp.id,
      titulo: `Compromisso: ${comp.titulo}`,
      dataHoraDisparo: new Date(this.lembreteData).toISOString(),
      canal: 'Local'
    });
    this.lembreteData = '';
  }
}
