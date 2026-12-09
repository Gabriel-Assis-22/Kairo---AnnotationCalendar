import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CanalLembrete, EspacoDeTrabalho, Lembrete } from '../../compartilhado/modelos/modelos-dominio';
import { formatarDataHora } from '../../compartilhado/utilitarios/utilitarios';
import { EstadoKairoService } from '../../nucleo/configuracao/estado-kairo.service';

@Component({
  selector: 'kairo-lembretes-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="kairo-pagina">
      <div class="kairo-cabecalho-pagina">
        <div>
          <h1>Lembretes e Espacos de Trabalho</h1>
          <p class="kairo-texto-suave">Gerencie alertas locais e separe seus projetos em espacos dedicados.</p>
        </div>
      </div>

      <div class="grade-duas-colunas">
        <!-- Lembretes -->
        <section class="kairo-card" aria-labelledby="titulo-lembretes">
          <h2 id="titulo-lembretes">Lembretes do espaco ativo</h2>

          <form class="form-bloco" (ngSubmit)="criarLembrete()">
            <div class="kairo-campo">
              <label for="l-titulo">Titulo do lembrete *</label>
              <input id="l-titulo" name="lTitulo" class="kairo-input" required [(ngModel)]="lembreteTitulo" placeholder="Ex: Entregar trabalho" />
            </div>

            <div class="linha-dupla">
              <div class="kairo-campo">
                <label for="l-data">Data e horario *</label>
                <input id="l-data" name="lData" type="datetime-local" class="kairo-input" required [(ngModel)]="lembreteData" />
              </div>

              <div class="kairo-campo">
                <label for="l-canal">Canal</label>
                <select id="l-canal" name="lCanal" class="kairo-select" [(ngModel)]="lembreteCanal">
                  <option value="Local">Notificacao local (Android/App)</option>
                  <option value="NoApp">Apenas dentro do aplicativo</option>
                </select>
              </div>
            </div>

            <button type="submit" class="kairo-btn kairo-btn-primario" [disabled]="!lembreteTitulo.trim() || !lembreteData">
              Criar lembrete
            </button>
          </form>

          @if (mensagemLembrete()) {
            <div class="kairo-alerta kairo-alerta-sucesso">{{ mensagemLembrete() }}</div>
          }

          <ul class="lista-simples">
            @for (item of estado.lembretesDoEspaco(); track item.id) {
              <li class="linha-item">
                <div>
                  <strong>{{ item.titulo }}</strong>
                  <div class="kairo-texto-suave">
                    {{ formatarDataHora(item.dataHoraDisparo) }} • {{ item.tipoAlvo }} •
                    {{ item.disparado ? 'Concluido' : 'Agendado' }}
                  </div>
                </div>
                <div class="acoes-linha">
                  @if (!item.disparado) {
                    <button type="button" class="kairo-btn kairo-btn-compacto" (click)="marcarDisparado(item)">
                      Concluir
                    </button>
                  }
                  <button type="button" class="kairo-btn kairo-btn-compacto kairo-btn-perigo" (click)="excluirLembrete(item)">
                    Excluir
                  </button>
                </div>
              </li>
            } @empty {
              <li class="kairo-texto-suave">Nenhum lembrete cadastrado neste espaco.</li>
            }
          </ul>
        </section>

        <!-- Espacos de Trabalho -->
        <section class="kairo-card" aria-labelledby="titulo-espacos">
          <h2 id="titulo-espacos">Espacos de trabalho</h2>

          <form class="form-bloco" (ngSubmit)="criarEspaco()">
            <div class="kairo-campo">
              <label for="e-nome">Nome do novo espaco *</label>
              <input id="e-nome" name="eNome" class="kairo-input" required [(ngModel)]="espacoNome" placeholder="Ex: Faculdade, Trabalho, Projetos" />
            </div>

            <div class="kairo-campo">
              <label for="e-desc">Descricao</label>
              <input id="e-desc" name="eDesc" class="kairo-input" [(ngModel)]="espacoDescricao" placeholder="Opcional" />
            </div>

            <div class="linha-cor">
              <label for="e-cor">Cor identificadora</label>
              <input id="e-cor" name="eCor" type="color" [(ngModel)]="espacoCor" class="input-cor" />
              <button type="submit" class="kairo-btn kairo-btn-primario" [disabled]="!espacoNome.trim()">Criar espaco</button>
            </div>
          </form>

          <ul class="lista-simples">
            @for (espaco of estado.espacosAtivos(); track espaco.id) {
              <li class="linha-item">
                <div class="espaco-info">
                  <span class="bolinha-cor" [style.background]="espaco.cor"></span>
                  <div>
                    <strong>{{ espaco.nome }}</strong>
                    @if (espaco.ehPadrao) {
                      <span class="kairo-badge kairo-badge-info">Padrao</span>
                    }
                    @if (espaco.descricao) {
                      <div class="kairo-texto-suave">{{ espaco.descricao }}</div>
                    }
                  </div>
                </div>
                <div class="acoes-linha">
                  <button
                    type="button"
                    class="kairo-btn kairo-btn-compacto"
                    [class.kairo-btn-primario]="estado.espacoAtivo()?.id === espaco.id"
                    (click)="selecionarEspaco(espaco)"
                  >
                    {{ estado.espacoAtivo()?.id === espaco.id ? 'Ativo' : 'Usar' }}
                  </button>
                  @if (!espaco.ehPadrao) {
                    <button type="button" class="kairo-btn kairo-btn-compacto kairo-btn-perigo" (click)="excluirEspaco(espaco)">
                      Excluir
                    </button>
                  }
                </div>
              </li>
            }
          </ul>
        </section>
      </div>
    </div>
  `,
  styles: `
    .grade-duas-colunas {
      display: grid;
      grid-template-columns: 1fr;
      gap: var(--espaco-4);
    }
    .grade-duas-colunas h2 {
      margin: 0 0 var(--espaco-3);
      font-size: 1.15rem;
    }
    .form-bloco {
      margin-bottom: var(--espaco-4);
      padding-bottom: var(--espaco-4);
      border-bottom: 1px solid var(--cor-borda);
    }
    .linha-dupla {
      display: grid;
      grid-template-columns: 1fr;
      gap: var(--espaco-2);
    }
    .linha-cor {
      display: flex;
      align-items: center;
      gap: var(--espaco-3);
      flex-wrap: wrap;
    }
    .input-cor {
      width: 48px;
      height: 44px;
      border-radius: var(--raio-sm);
      border: 1px solid var(--cor-borda);
      background: var(--cor-superficie-campo);
    }
    .lista-simples {
      list-style: none;
      margin: 0;
      padding: 0;
      display: flex;
      flex-direction: column;
      gap: var(--espaco-2);
    }
    .linha-item {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: var(--espaco-2);
      flex-wrap: wrap;
      padding: var(--espaco-3);
      border: 1px solid var(--cor-borda);
      border-radius: var(--raio-sm);
      background: var(--cor-superficie-elevada);
    }
    .espaco-info {
      display: flex;
      align-items: center;
      gap: var(--espaco-2);
    }
    .bolinha-cor {
      width: 14px;
      height: 14px;
      border-radius: 50%;
      flex-shrink: 0;
    }
    .acoes-linha {
      display: flex;
      gap: var(--espaco-2);
    }

    @media (min-width: 900px) {
      .grade-duas-colunas {
        grid-template-columns: repeat(2, 1fr);
        align-items: start;
      }
      .linha-dupla {
        grid-template-columns: repeat(2, 1fr);
      }
    }
  `
})
export class LembretesPage {
  readonly estado = inject(EstadoKairoService);
  readonly mensagemLembrete = signal<string | null>(null);

  lembreteTitulo = '';
  lembreteData = '';
  lembreteCanal: CanalLembrete = 'Local';

  espacoNome = '';
  espacoDescricao = '';
  espacoCor = '#0F766E';

  formatarDataHora = formatarDataHora;

  async criarLembrete(): Promise<void> {
    if (!this.lembreteTitulo.trim() || !this.lembreteData) return;
    await this.estado.criarLembreteAsync({
      tipoAlvo: 'Avulso',
      titulo: this.lembreteTitulo,
      dataHoraDisparo: new Date(this.lembreteData).toISOString(),
      canal: this.lembreteCanal
    });
    this.lembreteTitulo = '';
    this.lembreteData = '';
    this.mensagemLembrete.set('Lembrete agendado localmente e adicionado a fila de sincronizacao.');
  }

  async marcarDisparado(lembrete: Lembrete): Promise<void> {
    await this.estado.marcarLembreteDisparadoAsync(lembrete);
  }

  async excluirLembrete(lembrete: Lembrete): Promise<void> {
    await this.estado.excluirLembreteAsync(lembrete);
  }

  async criarEspaco(): Promise<void> {
    if (!this.espacoNome.trim()) return;
    const criado = await this.estado.criarEspacoAsync(this.espacoNome, this.espacoDescricao, this.espacoCor);
    await this.estado.selecionarEspacoAsync(criado.id);
    this.espacoNome = '';
    this.espacoDescricao = '';
  }

  async selecionarEspaco(espaco: EspacoDeTrabalho): Promise<void> {
    await this.estado.selecionarEspacoAsync(espaco.id);
  }

  async excluirEspaco(espaco: EspacoDeTrabalho): Promise<void> {
    await this.estado.excluirEspacoAsync(espaco.id);
  }
}
