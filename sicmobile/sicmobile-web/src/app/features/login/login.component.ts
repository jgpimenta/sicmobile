import { Component, inject, signal } from '@angular/core';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-login',
  template: `
    <main class="cartao">
      <svg class="simbolo" viewBox="1 0 30 32" aria-hidden="true">
        <rect class="celular" x="6" y="1" width="20" height="30" rx="4" />
        <rect class="tela" x="8.5" y="4" width="15" height="21" rx="1.5" />
        <rect class="tela" x="13.5" y="27" width="5" height="1.6" rx="0.8" />
        <path class="contorno" d="M3.39 19.59A13.6 4.2 -22 0 1 28.61 9.41" />
        <path class="contorno" d="M3.39 19.59A13.6 4.2 -22 0 0 28.61 9.41" />
        <path class="anel" d="M3.39 19.59A13.6 4.2 -22 0 1 28.61 9.41" />
        <circle class="planeta" cx="16" cy="14.5" r="6.2" />
        <path class="contorno frente" d="M3.39 19.59A13.6 4.2 -22 0 0 28.61 9.41" />
        <path class="anel" d="M3.39 19.59A13.6 4.2 -22 0 0 28.61 9.41" />
      </svg>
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
    .simbolo { display: block; width: 6rem; margin: 0 auto 0.75rem; fill: none; }
    .celular { fill: var(--cor-titulo); }
    .tela { fill: var(--cor-superficie); }
    .planeta { fill: var(--cor-destaque); stroke: var(--cor-superficie); stroke-width: 0.8; }
    .anel { stroke: var(--cor-titulo); stroke-width: 1.9; stroke-linecap: round; }
    .contorno { stroke: var(--cor-superficie); stroke-width: 4; }
    .contorno.frente { stroke-width: 3.4; stroke-dasharray: 0 3 23 99; }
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