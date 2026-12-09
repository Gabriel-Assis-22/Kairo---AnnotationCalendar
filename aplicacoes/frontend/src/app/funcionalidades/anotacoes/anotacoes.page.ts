import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { PainelAnexosComponent } from '../../compartilhado/componentes/painel-anexos.component';
import { Anotacao } from '../../compartilhado/modelos/modelos-dominio';
import { formatarDataHora } from '../../compartilhado/utilitarios/utilitarios';
import { EstadoKairoService } from '../../nucleo/configuracao/estado-kairo.service';

@Component({
  selector: 'kairo-anotacoes-page',
  standalone: true,
  imports: [CommonModule, FormsModule, PainelAnexosComponent],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="kairo-pagina">
      <div class="kairo-cabecalho-pagina">
        <div>
          <h1>Anotacoes</h1>
          <p class="kairo-texto-suave">Salvas localmente para leitura e edicao offline, com preservacao de conflitos.</p>
        </div>
        <button type="button" class="kairo-btn kairo-btn-primario" (click)="iniciarNova()">+ Nova anotacao</button>
      </div>

      <div class="layout-notas">
        <section class="kairo-card lista-notas-painel" aria-label="Lista de anotacoes">
          <input
            type="search"
            class="kairo-input"
            [ngModel]="busca()"
            (ngModelChange)="busca.set($event)"
            placeholder="Buscar anotacoes..."
            aria-label="Buscar anotacoes"
          />

          <ul class="lista-notas">
            @for (nota of anotacoesFiltradas(); track nota.id) {
              <li>
                <button
                  type="button"
                  class="item-nota"
                  [class.ativa]="selecionada()?.id === nota.id"
                  (click)="selecionar(nota)"
                >
                  <div class="item-nota-topo">
                    <strong>{{ nota.titulo }}</strong>
                    @if (nota.ehCopiaDeConflito) {
                      <span class="kairo-badge kairo-badge-alerta">Conflito preservado</span>
                    }
                  </div>
                  <span class="kairo-texto-suave">{{ formatarDataHora(nota.dataDeAtualizacao) }}</span>
                </button>
              </li>
            } @empty {
              <li class="kairo-texto-suave vazio">Nenhuma anotacao neste espaco.</li>
            }
          </ul>
        </section>

        <section class="kairo-card editor-nota" aria-label="Editor de anotacao">
          @if (!modoEditor()) {
            <div class="vazio-editor">
              <p class="kairo-texto-suave">Selecione uma anotacao para visualizar/editar ou crie uma nova.</p>
              <button type="button" class="kairo-btn kairo-btn-primario" (click)="iniciarNova()">Criar anotacao</button>
            </div>
          } @else {
            @if (selecionada()?.ehCopiaDeConflito) {
              <div class="kairo-alerta kairo-alerta-info">
                Esta anotacao foi criada automaticamente para preservar uma alteracao conflitante feita offline.
                Revise o conteudo e decida se deseja manter ou remover.
              </div>
            }

            @if (feedback()) {
              <div class="kairo-alerta kairo-alerta-sucesso" role="status">{{ feedback() }}</div>
            }

            <form (ngSubmit)="salvar()">
              <div class="kairo-campo">
                <label for="nota-titulo">Titulo *</label>
                <input id="nota-titulo" name="titulo" class="kairo-input" required [(ngModel)]="formTitulo" />
              </div>

              <div class="kairo-campo">
                <label for="nota-conteudo">Conteudo</label>
                <textarea
                  id="nota-conteudo"
                  name="conteudo"
                  class="kairo-textarea area-conteudo"
                  [(ngModel)]="formConteudo"
                  placeholder="Escreva suas anotacoes de aula, resumos ou ideias..."
                ></textarea>
              </div>

              <div class="acoes-editor">
                @if (selecionada(); as atual) {
                  <button type="button" class="kairo-btn kairo-btn-perigo" (click)="excluir(atual)">Excluir</button>
                }
                <button type="submit" class="kairo-btn kairo-btn-primario" [disabled]="!formTitulo.trim()">
                  Salvar anotacao
                </button>
              </div>
            </form>

            @if (selecionada(); as atual) {
              <kairo-painel-anexos tipoAlvo="Anotacao" [alvoId]="atual.id"></kairo-painel-anexos>
            }
          }
        </section>
      </div>
    </div>
  `,
  styles: `
    .layout-notas {
      display: grid;
      grid-template-columns: 1fr;
      gap: var(--espaco-4);
    }
    .lista-notas {
      list-style: none;
      margin: var(--espaco-3) 0 0;
      padding: 0;
      display: flex;
      flex-direction: column;
      gap: var(--espaco-2);
    }
    .item-nota {
      width: 100%;
      text-align: left;
      padding: var(--espaco-3);
      border-radius: var(--raio-sm);
      border: 1px solid var(--cor-borda);
      background: var(--cor-superficie-elevada);
      color: var(--cor-texto-principal);
      cursor: pointer;
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
    }
    .item-nota.ativa {
      border-color: var(--cor-destaque);
      background: var(--cor-secundaria-suave);
    }
    .item-nota-topo {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: var(--espaco-2);
      flex-wrap: wrap;
    }
    .area-conteudo {
      min-height: 240px;
    }
    .acoes-editor {
      display: flex;
      justify-content: flex-end;
      gap: var(--espaco-2);
      flex-wrap: wrap;
    }
    .vazio,
    .vazio-editor {
      text-align: center;
      padding: var(--espaco-6) var(--espaco-3);
    }

    @media (min-width: 840px) {
      .layout-notas {
        grid-template-columns: 320px 1fr;
        align-items: start;
      }
    }
  `
})
export class AnotacoesPage {
  readonly estado = inject(EstadoKairoService);

  readonly busca = signal('');
  readonly selecionada = signal<Anotacao | null>(null);
  readonly modoEditor = signal(false);
  readonly feedback = signal<string | null>(null);

  formTitulo = '';
  formConteudo = '';

  readonly anotacoesFiltradas = computed(() => {
    const termo = this.busca().trim().toLowerCase();
    return this.estado.anotacoesDoEspaco().filter((a) => {
      if (!termo) return true;
      return a.titulo.toLowerCase().includes(termo) || a.conteudo.toLowerCase().includes(termo);
    });
  });

  formatarDataHora = formatarDataHora;

  iniciarNova(): void {
    this.selecionada.set(null);
    this.formTitulo = '';
    this.formConteudo = '';
    this.feedback.set(null);
    this.modoEditor.set(true);
  }

  selecionar(nota: Anotacao): void {
    this.selecionada.set(nota);
    this.formTitulo = nota.titulo;
    this.formConteudo = nota.conteudo;
    this.feedback.set(null);
    this.modoEditor.set(true);
  }

  async salvar(): Promise<void> {
    if (!this.formTitulo.trim()) return;
    const atual = this.selecionada();

    if (!atual) {
      const criada = await this.estado.criarAnotacaoAsync(this.formTitulo, this.formConteudo);
      this.selecionada.set(criada);
    } else {
      const atualizada = await this.estado.atualizarAnotacaoAsync(atual, this.formTitulo, this.formConteudo);
      this.selecionada.set(atualizada);
    }

    this.feedback.set('Anotacao salva localmente e enfileirada para sincronizacao.');
  }

  async excluir(nota: Anotacao): Promise<void> {
    await this.estado.excluirAnotacaoAsync(nota);
    this.selecionada.set(null);
    this.modoEditor.set(false);
  }
}
