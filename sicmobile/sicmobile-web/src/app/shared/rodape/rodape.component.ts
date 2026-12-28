import { Component } from '@angular/core';
import { IconeComponent } from '../icone/icone.component';
import { REDES_SOCIAIS } from '../redes-sociais';

@Component({
  selector: 'app-rodape',
  imports: [IconeComponent],
  template: `
    <footer>
      <nav class="links" aria-label="Links do Governo de São Paulo">
        <a href="https://www.ouvidoria.sp.gov.br/Portal/Default.aspx" target="_blank" rel="noopener"
          >Ouvidoria</a
        >
        <a href="https://www.transparencia.sp.gov.br/" target="_blank" rel="noopener"
          >Transparência</a
        >
        <a href="http://www.sic.sp.gov.br/" target="_blank" rel="noopener">SIC</a>
      </nav>
      <div class="redes">
        @for (rede of redes; track rede.url) {
          <a
            [href]="rede.url"
            target="_blank"
            rel="noopener"
            [attr.aria-label]="rede.nome + ' do Governo de São Paulo'"
          >
            <app-icone [nome]="rede.icone" />
          </a>
        }
      </div>
      <a class="logo" href="https://www.saopaulo.sp.gov.br/" target="_blank" rel="noopener">
        <img
          src="img/logo-governo-do-estado-sp.png"
          alt="Governo do Estado de São Paulo"
          width="206"
          height="38"
        />
      </a>
      <span class="prodesp">Prodesp - Tecnologia da Informação</span>
    </footer>
  `,
  styles: `
    footer {
      display: flex;
      flex-direction: column;
      align-items: center;
      gap: 1rem;
      padding: 1.5rem 1rem;
      background: #000;
      color: #fff;
      font-size: 0.875rem;
    }
    a {
      color: inherit;
    }
    .links {
      display: flex;
      flex-wrap: wrap;
      justify-content: center;
      gap: 0.25rem 1.5rem;
    }
    .links a {
      padding: 0.5rem 0;
      font-weight: 600;
      text-decoration: none;
    }
    .links a:hover {
      text-decoration: underline;
    }
    .redes {
      display: flex;
      flex-wrap: wrap;
      justify-content: center;
    }
    .redes a {
      display: inline-flex;
      padding: 0.75rem;
    }
    .logo img {
      display: block;
    }

    @media (min-width: 1000px) {
      footer {
        flex-direction: row;
        justify-content: space-between;
        padding: 1.5rem 2.25rem;
      }
      .redes {
        display: none;
      }
      .logo {
        order: -1;
      }
    }
  `,
})
export class RodapeComponent {
  readonly redes = REDES_SOCIAIS;
}
