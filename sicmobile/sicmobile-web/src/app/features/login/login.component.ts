import { Component, inject, signal } from '@angular/core';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-login',
  template: `
    <main class="centro">
      <h1>SIC-MOBILE</h1>
      <p>Acesse com sua conta gov.br</p>
      <button (click)="entrar()" [disabled]="carregando()">Entrar com Gov.br</button>
      @if (erro()) {
        <p class="erro">{{ erro() }}</p>
      }
    </main>
  `,
  styles: [`
    .centro { display:flex; flex-direction:column; align-items:center; gap:16px; margin-top:20vh; }
    button { padding:12px 24px; font-size:16px; cursor:pointer; }
    .erro { color:#b00020; }
  `]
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