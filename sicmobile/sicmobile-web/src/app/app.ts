import { Component, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter } from 'rxjs';
import { AuthService } from './core/auth/auth.service';
import { BarraGovernoComponent } from './shared/barra-governo/barra-governo.component';
import { CabecalhoComponent } from './shared/cabecalho/cabecalho.component';
import { MenuComponent } from './shared/menu/menu.component';
import { RodapeComponent } from './shared/rodape/rodape.component';

/** A partir desta largura o menu fica fixo ao lado; abaixo, abre por cima da página. */
const TELA_LARGA = '(min-width: 1000px)';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, BarraGovernoComponent, CabecalhoComponent, MenuComponent, RodapeComponent],
  template: `
    <button type="button" class="pular" (click)="conteudo.focus()">Ir para o conteúdo</button>
    <app-barra-governo />
    @if (auth.autenticado()) {
      <app-cabecalho [menuAberto]="menuVisivel()" (alternarMenu)="alternarMenu()" />
    }
    <div class="corpo">
      @if (auth.autenticado()) {
        @if (menuVisivel() && !telaLarga()) {
          <div class="fundo" (click)="menuVisivel.set(false)"></div>
        }
        <app-menu
          id="menu-principal"
          [class.aberto]="menuVisivel()"
          [class.compacto]="!menuVisivel()"
        />
      }
      <div class="conteudo" #conteudo tabindex="-1">
        <router-outlet />
      </div>
    </div>
    <app-rodape />
  `,
  styleUrl: './app.css',
  host: { '(document:keydown.escape)': 'fecharMenuSobreposto()' }
})
export class App {
  readonly auth = inject(AuthService);

  private readonly consulta = window.matchMedia?.(TELA_LARGA);
  readonly telaLarga = signal(this.consulta?.matches ?? true);
  readonly menuVisivel = signal(this.telaLarga());

  constructor() {
    this.consulta?.addEventListener('change', ({ matches }) => {
      this.telaLarga.set(matches);
      this.menuVisivel.set(matches);
    });
    inject(Router)
      .events.pipe(
        filter(e => e instanceof NavigationEnd),
        takeUntilDestroyed()
      )
      .subscribe(() => this.fecharMenuSobreposto());
  }

  alternarMenu(): void {
    this.menuVisivel.update(v => !v);
  }

  fecharMenuSobreposto(): void {
    if (!this.telaLarga()) {
      this.menuVisivel.set(false);
    }
  }
}
