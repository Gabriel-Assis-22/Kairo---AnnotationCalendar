import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { AutenticacaoService } from '../../nucleo/autenticacao/autenticacao.service';
import { EstadoKairoService } from '../../nucleo/configuracao/estado-kairo.service';

type ModoAuth = 'login' | 'cadastro' | 'recuperacao';

@Component({
  selector: 'kairo-entrar-page',
  standalone: true,
  imports: [CommonModule, FormsModule],
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <div class="auth-container">
      <section class="auth-card superficie-regional" aria-labelledby="auth-titulo">
        <div class="auth-cabecalho">
          <div class="logo-badge">K</div>
          <div>
            <h1 id="auth-titulo">Kairo</h1>
            <p class="kairo-texto-suave">Organizacao pessoal offline-first para Web e Android</p>
          </div>
        </div>

        <div class="abas-modo" role="tablist">
          <button
            type="button"
            role="tab"
            [attr.aria-selected]="modo() === 'login'"
            class="aba-btn"
            [class.ativa]="modo() === 'login'"
            (click)="definirModo('login')"
          >
            Entrar
          </button>
          <button
            type="button"
            role="tab"
            [attr.aria-selected]="modo() === 'cadastro'"
            class="aba-btn"
            [class.ativa]="modo() === 'cadastro'"
            (click)="definirModo('cadastro')"
          >
            Criar conta
          </button>
          <button
            type="button"
            role="tab"
            [attr.aria-selected]="modo() === 'recuperacao'"
            class="aba-btn"
            [class.ativa]="modo() === 'recuperacao'"
            (click)="definirModo('recuperacao')"
          >
            Recuperar
          </button>
        </div>

        @if (auth.motivoDesconexao()) {
          <div class="kairo-alerta kairo-alerta-info" role="status">{{ auth.motivoDesconexao() }}</div>
        }
        @if (erro()) {
          <div class="kairo-alerta kairo-alerta-erro" role="alert">{{ erro() }}</div>
        }
        @if (sucesso()) {
          <div class="kairo-alerta kairo-alerta-sucesso" role="status">{{ sucesso() }}</div>
        }

        <form (ngSubmit)="enviar()" novalidate>
          @if (modo() === 'cadastro') {
            <div class="kairo-campo">
              <label for="nome">Nome</label>
              <input
                id="nome"
                name="nome"
                type="text"
                class="kairo-input"
                autocomplete="name"
                required
                [(ngModel)]="nome"
                placeholder="Como voce prefere ser chamado"
              />
            </div>
          }

          <div class="kairo-campo">
            <label for="email">E-mail</label>
            <input
              id="email"
              name="email"
              type="email"
              class="kairo-input"
              autocomplete="email"
              required
              [(ngModel)]="email"
              placeholder="voce@exemplo.com"
            />
          </div>

          @if (modo() !== 'recuperacao') {
            <div class="kairo-campo">
              <label for="senha">Senha</label>
              <input
                id="senha"
                name="senha"
                type="password"
                class="kairo-input"
                [attr.autocomplete]="modo() === 'cadastro' ? 'new-password' : 'current-password'"
                required
                minlength="8"
                [(ngModel)]="senha"
                placeholder="Minimo de 8 caracteres com letra e numero"
              />
            </div>
          }

          <button type="submit" class="kairo-btn kairo-btn-primario btn-enviar" [disabled]="carregando()">
            @if (carregando()) {
              Processando...
            } @else if (modo() === 'login') {
              Entrar no Kairo
            } @else if (modo() === 'cadastro') {
              Criar conta e entrar
            } @else {
              Enviar instrucoes
            }
          </button>
        </form>
      </section>
    </div>
  `,
  styles: `
    .auth-container {
      min-height: 100dvh;
      display: flex;
      align-items: center;
      justify-content: center;
      padding: var(--espaco-4);
    }
    .auth-card {
      width: 100%;
      max-width: 440px;
      border-radius: var(--raio-lg);
      padding: var(--espaco-6);
    }
    .auth-cabecalho {
      display: flex;
      align-items: center;
      gap: var(--espaco-3);
      margin-bottom: var(--espaco-5);
    }
    .auth-cabecalho h1 {
      margin: 0;
      font-size: 1.5rem;
    }
    .auth-cabecalho p {
      margin: 0.15rem 0 0;
    }
    .logo-badge {
      width: 48px;
      height: 48px;
      border-radius: var(--raio-md);
      background: var(--cor-secundaria);
      color: #ffffff;
      display: grid;
      place-items: center;
      font-size: 1.4rem;
      font-weight: 800;
      flex-shrink: 0;
    }
    .abas-modo {
      display: grid;
      grid-template-columns: repeat(3, 1fr);
      gap: var(--espaco-2);
      margin-bottom: var(--espaco-4);
    }
    .aba-btn {
      min-height: 40px;
      border-radius: var(--raio-sm);
      border: 1px solid var(--cor-borda);
      background: var(--cor-superficie-elevada);
      color: var(--cor-texto-principal);
      font-weight: 600;
      cursor: pointer;
    }
    .aba-btn.ativa {
      background: var(--cor-destaque);
      border-color: var(--cor-destaque);
      color: var(--cor-destaque-contraste);
    }
    .btn-enviar {
      width: 100%;
      margin-top: var(--espaco-2);
    }
  `
})
export class EntrarPage {
  readonly auth = inject(AutenticacaoService);
  private readonly _estado = inject(EstadoKairoService);
  private readonly _router = inject(Router);

  readonly modo = signal<ModoAuth>('login');
  readonly carregando = signal(false);
  readonly erro = signal<string | null>(null);
  readonly sucesso = signal<string | null>(null);

  nome = '';
  email = '';
  senha = '';

  definirModo(novoModo: ModoAuth): void {
    this.modo.set(novoModo);
    this.erro.set(null);
    this.sucesso.set(null);
  }

  async enviar(): Promise<void> {
    this.erro.set(null);
    this.sucesso.set(null);

    if (!this.email.trim()) {
      this.erro.set('Informe um e-mail valido.');
      return;
    }

    if (this.modo() === 'cadastro' && !this.nome.trim()) {
      this.erro.set('Informe seu nome.');
      return;
    }

    if (this.modo() !== 'recuperacao' && this.senha.length < 8) {
      this.erro.set('A senha deve ter pelo menos 8 caracteres.');
      return;
    }

    this.carregando.set(true);
    try {
      if (this.modo() === 'login') {
        await this.auth.loginAsync(this.email.trim(), this.senha);
        await this._estado.inicializarAposLoginAsync();
        await this._router.navigate(['/app/inicio']);
      } else if (this.modo() === 'cadastro') {
        await this.auth.registrarAsync(this.nome.trim(), this.email.trim(), this.senha);
        await this._estado.inicializarAposLoginAsync();
        await this._router.navigate(['/app/inicio']);
      } else {
        const msg = await this.auth.solicitarRecuperacaoSenhaAsync(this.email.trim());
        this.sucesso.set(msg);
      }
    } catch (e: unknown) {
      const err = e as { error?: { detail?: string; title?: string }; status?: number };
      if (err?.status === 0) {
        this.erro.set('Nao foi possivel conectar ao servidor. A API pode estar iniciando — tente novamente em instantes.');
      } else {
        this.erro.set(err?.error?.detail ?? err?.error?.title ?? 'Nao foi possivel concluir a operacao.');
      }
    } finally {
      this.carregando.set(false);
    }
  }
}
