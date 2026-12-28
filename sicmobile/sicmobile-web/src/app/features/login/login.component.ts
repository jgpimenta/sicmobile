import { Component, inject, signal } from '@angular/core';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-login',
  template: `
    <main class="cartao">
      <h1>SIC-MOBILE</h1>
      <p class="secretaria">Secretaria de Esportes do Estado de São Paulo</p>
      <p>Acesse com sua conta gov.br</p>
      <button type="button" (click)="entrar()" [disabled]="carregando()">
        <span>Entrar com <strong>gov.br</strong></span>
      </button>
      @if (erro()) {
        <p class="erro" role="alert">{{ erro() }}</p>
      }
    </main>
  `,
  styles: `
    :host { display: flex; justify-content: center; padding: 12vh 1rem 3rem; }
    .cartao { width: 100%; max-width: 440px; padding: 2rem 1.5rem; background: var(--cor-superficie); border: 1px solid var(--cor-borda); border-top: 4px solid var(--cor-destaque); border-radius: 4px; text-align: center; }
    h1 { margin: 0; padding: 0; border: 0; font-size: 2rem; font-weight: 700; }
    p { margin: 1.5rem 0 1rem; }
    .secretaria { margin: 0.25rem 0 0; color: var(--cor-suave); }
    button { width: 100%; max-width: 280px; border-color: var(--cor-govbr); background: var(--cor-govbr); color: #fff; font-size: 1.125rem; }
    button:hover:enabled { background: #0c326f; }
    button strong { font-weight: 700; }
  `
})
export class LoginComponent {
  private readonly auth = inject(AuthService);
  readonly carregando = signal(false);
  readonly erro = signal<string | null>(null);

  async entrar(): Promise<void> {
    this.carregando.set(true);
    try {
      await this.auth.iniciarLogin();
    } catch {
      this.erro.set('Não foi possível iniciar o login. Tente novamente.');
      this.carregando.set(false);
    }
  }
}