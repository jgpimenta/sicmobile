import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { IconeComponent } from '../icone/icone.component';

/** Itens do menu lateral. Abrir, fechar e recolher ficam com o App, que monta a página. */
@Component({
  selector: 'app-menu',
  imports: [RouterLink, RouterLinkActive, IconeComponent],
  template: `
    <nav aria-label="Menu principal">
      <a
        routerLink="/"
        routerLinkActive="ativo"
        ariaCurrentWhenActive="page"
        [routerLinkActiveOptions]="{ exact: true }"
        title="Início"
      >
        <app-icone nome="inicio" /> <span>Início</span>
      </a>
      <a
        routerLink="/tarefas"
        routerLinkActive="ativo"
        ariaCurrentWhenActive="page"
        title="Minhas tarefas"
      >
        <app-icone nome="tarefas" /> <span>Minhas tarefas</span>
      </a>
      @if (auth.ehGestao()) {
        <strong class="secao"><span>Gestão</span></strong>
        <a
          routerLink="/checklists/novo"
          routerLinkActive="ativo"
          ariaCurrentWhenActive="page"
          title="Criar checklist"
        >
          <app-icone nome="criar" /> <span>Criar checklist</span>
        </a>
        <a
          routerLink="/avaliacoes"
          routerLinkActive="ativo"
          ariaCurrentWhenActive="page"
          title="Listagem de checklist"
        >
          <app-icone nome="avaliar" /> <span>Listagem de checklist</span>
        </a>
        <a
          routerLink="/usuarios"
          routerLinkActive="ativo"
          ariaCurrentWhenActive="page"
          title="Usuários"
        >
          <app-icone nome="usuario" /> <span>Usuários</span>
        </a>
      }
    </nav>
  `,
  styles: `
    nav {
      display: flex;
      flex-direction: column;
      padding-top: 1rem;
    }
    a,
    .secao {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      min-height: 48px;
      padding: 0 1.25rem 0 1rem;
      border-bottom: 1px solid var(--cor-divisoria);
      white-space: nowrap;
    }
    a {
      border-left: 4px solid transparent;
      color: var(--cor-texto);
      font-weight: 600;
      text-decoration: none;
    }
    a:hover {
      background: var(--cor-fundo);
    }
    a.ativo {
      border-left-color: var(--cor-destaque);
      color: var(--cor-titulo);
      font-weight: 700;
    }
    a.ativo app-icone {
      color: var(--cor-destaque);
    }
    .secao {
      padding-left: 1.25rem;
      color: var(--cor-suave);
      font-size: 0.8125rem;
      text-transform: uppercase;
    }

    @media (min-width: 1000px) {
      :host(.compacto) span {
        position: absolute;
        width: 1px;
        height: 1px;
        overflow: hidden;
        clip-path: inset(50%);
      }
      :host(.compacto) .secao {
        min-height: 1rem;
      }
    }
  `,
})
export class MenuComponent {
  readonly auth = inject(AuthService);
}
