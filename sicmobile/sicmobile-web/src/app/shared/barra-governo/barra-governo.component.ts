import { Component, inject } from '@angular/core';
import { AcessibilidadeService } from '../../core/acessibilidade/acessibilidade.service';
import { IconeComponent } from '../icone/icone.component';
import { REDES_SOCIAIS } from '../redes-sociais';

/** Faixa padrão do Governo de SP: logo, redes sociais e acessibilidade. */
@Component({
  selector: 'app-barra-governo',
  imports: [IconeComponent],
  template: `
    <a class="logo" href="https://www.saopaulo.sp.gov.br/" target="_blank" rel="noopener">
      <img
        src="img/logo-governo-do-estado-sp.png"
        alt="Governo do Estado de São Paulo"
        width="206"
        height="38"
      />
    </a>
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
      <span>/governosp</span>
    </div>
    <div class="acessibilidade" role="group" aria-label="Acessibilidade">
      <button
        type="button"
        aria-label="Aumentar a letra"
        [disabled]="!acessibilidade.podeAumentar()"
        (click)="acessibilidade.aumentarFonte()"
      >
        A+
      </button>
      <button
        type="button"
        aria-label="Diminuir a letra"
        [disabled]="!acessibilidade.podeDiminuir()"
        (click)="acessibilidade.diminuirFonte()"
      >
        A-
      </button>
      <button
        type="button"
        aria-label="Alto contraste"
        [attr.aria-pressed]="acessibilidade.contraste()"
        (click)="acessibilidade.alternarContraste()"
      >
        <app-icone nome="contraste" />
      </button>
    </div>
  `,
  styles: `
    :host {
      display: flex;
      align-items: center;
      gap: 1rem;
      min-height: 56px;
      padding-right: 1rem;
      background: var(--cor-superficie);
      border-bottom: 3px solid var(--cor-faixa);
    }
    .logo {
      display: flex;
      align-items: center;
      align-self: stretch;
      padding: 8px 32px 8px 16px;
      background: #000;
      border-radius: 0 28px 28px 0;
    }
    .logo img {
      display: block;
      width: auto;
      height: 34px;
    }
    .redes {
      display: none;
      align-items: center;
      gap: 0.25rem;
      margin-left: auto;
      color: var(--cor-texto);
      font-size: 0.875rem;
    }
    .redes a {
      display: inline-flex;
      padding: 0.5rem;
      color: inherit;
      border-radius: 50%;
    }
    .redes a:hover {
      background: var(--cor-fundo);
    }
    .acessibilidade {
      display: flex;
      gap: 0.375rem;
      margin-left: auto;
    }
    button {
      width: 32px;
      height: 32px;
      min-height: 0;
      padding: 0;
      font-size: 13px;
      line-height: 1;
      border: 1px solid var(--cor-texto);
    }
    button[aria-pressed='true'] {
      background: var(--cor-acao);
      color: var(--cor-acao-texto);
    }

    @media (min-width: 1000px) {
      .redes {
        display: flex;
      }
      .acessibilidade {
        margin-left: 0;
        padding-left: 1rem;
        border-left: 1px solid var(--cor-borda);
      }
    }
  `,
})
export class BarraGovernoComponent {
  readonly acessibilidade = inject(AcessibilidadeService);
  readonly redes = REDES_SOCIAIS;
}
