import { Component, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';
import { IconeComponent } from '../../shared/icone/icone.component';

@Component({
  selector: 'app-home',
  imports: [RouterLink, IconeComponent],
  template: `
    <main class="pagina">
      <h1>Bem-vindo, {{ auth.nome() }}</h1>
      <p>Perfil: {{ auth.perfil() }}</p>
      <div class="atalhos">
        <a routerLink="/tarefas">
          <span class="icone"><app-icone nome="tarefas" /></span>
          <span><strong>Minhas tarefas</strong> Tire e envie as fotos dos checklists atribuídos a você.</span>
        </a>
        @if (auth.ehGestao()) {
          <a routerLink="/checklists/novo">
            <span class="icone"><app-icone nome="criar" /></span>
            <span><strong>Criar checklist</strong> Defina os itens a fotografar, o prazo e os executores.</span>
          </a>
          <a routerLink="/avaliacoes">
            <span class="icone"><app-icone nome="avaliar" /></span>
            <span><strong>Listagem de checklist</strong> Consulte e edite os checklists, aprove ou recuse as fotos e finalize.</span>
          </a>
          <a routerLink="/usuarios">
            <span class="icone"><app-icone nome="usuario" /></span>
            <span><strong>Usuários</strong> Cadastre quem pode entrar no sistema e receber checklists.</span>
          </a>
        }
      </div>
    </main>
  `,
  styles: `
    .atalhos { display: grid; grid-template-columns: repeat(auto-fill, minmax(min(100%, 320px), 1fr)); gap: 1rem; margin-top: 1.5rem; }
    a { display: flex; align-items: center; gap: 1rem; padding: 0.75rem; background: var(--cor-superficie); border: 1px solid var(--cor-borda); border-radius: 4px; color: inherit; text-decoration: none; }
    a:hover { border-color: var(--cor-titulo); box-shadow: 0 2px 8px rgb(0 0 0 / 15%); }
    .icone { display: flex; align-items: center; justify-content: center; flex: none; width: 72px; height: 72px; background: var(--cor-acao); color: var(--cor-acao-texto); border-radius: 4px; font-size: 1.75rem; }
    strong { display: block; color: var(--cor-titulo); font-size: 1.125rem; }
  `
})
export class HomeComponent {
  readonly auth = inject(AuthService);
}
