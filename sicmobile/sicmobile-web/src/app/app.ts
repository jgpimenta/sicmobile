import { Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth/auth.service';
import { MenuComponent } from './shared/menu/menu.component';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, MenuComponent],
  template: `
    @if (auth.autenticado()) {
      <app-menu />
    }
    <router-outlet />
  `
})
export class App {
  readonly auth = inject(AuthService);
}