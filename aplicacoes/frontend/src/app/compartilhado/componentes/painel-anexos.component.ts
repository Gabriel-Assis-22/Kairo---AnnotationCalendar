import { ChangeDetectionStrategy, Component, inject, input, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Anexo, TipoAlvoAnexo } from '../modelos/modelos-dominio';
import { formatarTamanhoArquivo } from '../utilitarios/utilitarios';
import { EstadoKairoService } from '../../nucleo/configuracao/estado-kairo.service';

@Component({
  selector: 'kairo-painel-anexos',
  standalone: true,
  imports: [CommonModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="painel-anexos">
      <div class="cabecalho-anexos">
        <strong>Anexos ({{ anexos().length }})</strong>
        <label class="kairo-btn kairo-btn-compacto" [attr.aria-label]="'Adicionar anexo'">
          + Anexar arquivo
          <input
            type="file"
            hidden
            accept=".pdf,.png,.jpg,.jpeg,.webp,.txt,.md,.docx,.xlsx"
            (change)="aoSelecionarArquivo($event)"
          />
        </label>
      </div>

      @if (erro()) {
        <div class="kairo-alerta kairo-alerta-erro" role="alert">{{ erro() }}</div>
      }

      @if (anexos().length === 0) {
        <p class="kairo-texto-suave">Nenhum anexo vinculado (PDF, imagens, texto ou Office ate 5 MB).</p>
      } @else {
        <ul class="lista-anexos">
          @for (anexo of anexos(); track anexo.id) {
            <li class="item-anexo">
              <div class="info-anexo">
                <span class="nome-anexo">{{ anexo.nomeOriginal }}</span>
                <span class="kairo-texto-suave">
                  {{ formatarTamanho(anexo.tamanhoEmBytes) }}
                  @if (anexo.pendenteEnvio) {
                    • Pendente envio
                  }
                </span>
              </div>
              <div class="acoes-anexo">
                <button type="button" class="kairo-btn kairo-btn-compacto" (click)="baixar(anexo)">
                  Baixar
                </button>
                <button type="button" class="kairo-btn kairo-btn-compacto kairo-btn-perigo" (click)="excluir(anexo)">
                  Remover
                </button>
              </div>
            </li>
          }
        </ul>
      }
    </div>
  `,
  styles: `
    .painel-anexos {
      margin-top: var(--espaco-4);
      padding-top: var(--espaco-3);
      border-top: 1px solid var(--cor-borda);
    }
    .cabecalho-anexos {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: var(--espaco-2);
      flex-wrap: wrap;
      margin-bottom: var(--espaco-2);
    }
    .lista-anexos {
      list-style: none;
      margin: 0;
      padding: 0;
      display: flex;
      flex-direction: column;
      gap: var(--espaco-2);
    }
    .item-anexo {
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: var(--espaco-2);
      flex-wrap: wrap;
      padding: var(--espaco-2) var(--espaco-3);
      border: 1px solid var(--cor-borda);
      border-radius: var(--raio-sm);
      background: var(--cor-superficie-elevada);
    }
    .info-anexo {
      display: flex;
      flex-direction: column;
      min-width: 0;
    }
    .nome-anexo {
      font-weight: 600;
      font-size: 0.875rem;
      overflow-wrap: anywhere;
    }
    .acoes-anexo {
      display: flex;
      gap: var(--espaco-2);
    }
  `
})
export class PainelAnexosComponent {
  private readonly _estado = inject(EstadoKairoService);

  readonly tipoAlvo = input.required<TipoAlvoAnexo>();
  readonly alvoId = input.required<string>();
  readonly erro = signal<string | null>(null);

  anexos(): Anexo[] {
    return this._estado.obterAnexosDoAlvo(this.tipoAlvo(), this.alvoId());
  }

  formatarTamanho(bytes: number): string {
    return formatarTamanhoArquivo(bytes);
  }

  async aoSelecionarArquivo(evento: Event): Promise<void> {
    this.erro.set(null);
    const inputEl = evento.target as HTMLInputElement;
    const arquivo = inputEl.files?.[0];
    if (!arquivo) return;

    try {
      await this._estado.adicionarAnexoAsync(this.tipoAlvo(), this.alvoId(), arquivo);
    } catch (e: unknown) {
      this.erro.set((e as Error)?.message ?? 'Nao foi possivel anexar o arquivo.');
    } finally {
      inputEl.value = '';
    }
  }

  async baixar(anexo: Anexo): Promise<void> {
    this.erro.set(null);
    try {
      await this._estado.baixarAnexoAsync(anexo);
    } catch {
      this.erro.set('Nao foi possivel baixar este anexo agora. Verifique sua conexao.');
    }
  }

  async excluir(anexo: Anexo): Promise<void> {
    await this._estado.excluirAnexoAsync(anexo);
  }
}
