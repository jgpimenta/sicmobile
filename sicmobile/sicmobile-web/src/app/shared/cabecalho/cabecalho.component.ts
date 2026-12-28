import { Component, inject, input, output } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { IconeComponent } from '../icone/icone.component';

@Component({
  selector: 'app-cabecalho',
  imports: [RouterLink, IconeComponent],
  template: `
    <button
      type="button"
      class="alternar"
      aria-label="Menu"
      aria-controls="menu-principal"
      [attr.aria-expanded]="menuAberto()"
      (click)="alternarMenu.emit()"
    >
      <app-icone nome="menu" />
    </button>
    <a class="sistema" routerLink="/">SIC-MOBILE</a>
    <span class="usuario">
      <span class="avatar"><app-icone nome="usuario" /></span>
      <span class="nome">{{ auth.nome() }}</span>
    </span>
    <button type="button" class="sair" aria-label="Sair" (click)="auth.sair()">
      <app-icone nome="sair" /> <span>Sair</span>
    </button>
  `,
  styles: `
    :host {
      position: sticky;
      top: 0;
      z-index: 20;
      display: flex;
      align-items: center;
      gap: 0.75rem;
      min-height: 56px;
      padding: 0 0.75rem;
      background: var(--cor-superficie);
      box-shadow: 0 1px 4px rgb(0 0 0 / 15%);
    }
    .alternar,
    .sair {
      border-color: transparent;
      padding: 0 0.75rem;
    }
    .sistema {
      color: var(--cor-titulo);
      font-size: 1.375rem;
      font-weight: 700;
      white-space: nowrap;
      text-decoration: none;
    }
    .usuario {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      min-width: 0;
      margin-left: auto;
      font-weight: 500;
    }
    .avatar {
      display: none;
      padding: 0.5rem;
      border-radius: 50%;
      background: var(--cor-fundo);
    }
    .nome {
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
    .sair span {
      display: none;
    }

    @media (min-width: 1000px) {
      :host {
        min-height: 64px;
        padding: 0 1.25rem;
      }
      .avatar {
        display: inline-flex;
      }
      .sair span {
        display: inline;
      }
    }
  `,
})
export class CabecalhoComponent {
  readonly auth = inject(AuthService);
  readonly menuAberto = input.required<boolean>();
  readonly alternarMenu = output<void>();
}
