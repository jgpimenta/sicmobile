import { Component, computed, input } from '@angular/core';
import { ICONES, NomeIcone } from './icones';

/** Ícone decorativo: o texto ao lado, ou o aria-label do botão, é que diz o que ele significa. */
@Component({
  selector: 'app-icone',
  template: `
    <svg [attr.viewBox]="icone().area" aria-hidden="true" focusable="false">
      <path [attr.d]="icone().traco" />
    </svg>
  `,
  styles: `
    :host {
      display: inline-flex;
      width: 1.125em;
      height: 1.125em;
      flex: none;
    }
    svg {
      width: 100%;
      height: 100%;
      fill: currentColor;
    }
  `,
})
export class IconeComponent {
  readonly nome = input.required<NomeIcone>();
  readonly icone = computed(() => ICONES[this.nome()]);
}
