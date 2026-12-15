import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-menu',
  imports: [RouterLink],
  template: `
    <nav class="menu">
      <strong>SICGEO</strong>
      <a routerLink="/">Início</a>
      <span class="usuario">{{ auth.nome() }}</span>
      <button (click)="auth.sair()">Sair</button>
    </nav>
  `,
  styles: [`
    .menu { display:flex; gap:16px; align-items:center; padding:12px 24px; background:#1d4f3a; color:#fff; }
    .menu a { color:#fff; text-decoration:none; }
    .usuario { margin-left:auto; }
    button { cursor:pointer; }
  `]
})
export class MenuComponent {
  readonly auth = inject(AuthService);
}