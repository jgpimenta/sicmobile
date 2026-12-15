import { Component, inject } from '@angular/core';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-home',
  template: `
    <main class="conteudo">
      <h1>Bem-vindo, {{ auth.nome() }}</h1>
      <p>Perfil: {{ auth.perfil() }}</p>
    </main>
  `,
  styles: [`.conteudo { padding:24px; }`]
})
export class HomeComponent {
  readonly auth = inject(AuthService);
}