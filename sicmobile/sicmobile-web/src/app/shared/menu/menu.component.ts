import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-menu',
  imports: [RouterLink, RouterLinkActive],
  template: `
    <nav class="menu">
      <strong>SIC-MOBILE</strong>
      <a routerLink="/" routerLinkActive="ativo" [routerLinkActiveOptions]="{ exact: true }">Início</a>
      <a routerLink="/tarefas" routerLinkActive="ativo">Minhas tarefas</a>
      @if (auth.ehGestao()) {
        <a routerLink="/checklists/novo" routerLinkActive="ativo">Criar checklist</a>
        <a routerLink="/avaliacoes" routerLinkActive="ativo">Avaliar envios</a>
      }
      <span class="usuario">{{ auth.nome() }}</span>
      <button (click)="auth.sair()">Sair</button>
    </nav>
  `,
  styles: [`
    .menu { display:flex; flex-wrap:wrap; gap:16px; align-items:center; padding:12px 24px; background:#1d4f3a; color:#fff; }
    .menu a { color:#fff; text-decoration:none; }
    .menu a.ativo { text-decoration:underline; }
    .usuario { margin-left:auto; }
    button { cursor:pointer; }
  `]
})
export class MenuComponent {
  readonly auth = inject(AuthService);
}