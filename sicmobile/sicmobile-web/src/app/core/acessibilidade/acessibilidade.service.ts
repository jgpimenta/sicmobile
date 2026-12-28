import { Injectable, signal } from '@angular/core';

const CHAVE = 'sicmobile.acessibilidade';
const FONTE_MIN = 90;
const FONTE_MAX = 150;
const PASSO = 10;

interface Preferencias {
  /** Percentual do tamanho padrão do navegador. */
  fonte: number;
  contraste: boolean;
}

/** Tamanho da letra e alto contraste, guardados neste navegador. */
@Injectable({ providedIn: 'root' })
export class AcessibilidadeService {
  private readonly preferencias = signal<Preferencias>(ler());

  constructor() {
    this.aplicar(this.preferencias());
  }

  readonly contraste = () => this.preferencias().contraste;
  readonly podeAumentar = () => this.preferencias().fonte < FONTE_MAX;
  readonly podeDiminuir = () => this.preferencias().fonte > FONTE_MIN;

  aumentarFonte(): void {
    this.alterar({ fonte: Math.min(this.preferencias().fonte + PASSO, FONTE_MAX) });
  }

  diminuirFonte(): void {
    this.alterar({ fonte: Math.max(this.preferencias().fonte - PASSO, FONTE_MIN) });
  }

  alternarContraste(): void {
    this.alterar({ contraste: !this.preferencias().contraste });
  }

  private alterar(mudanca: Partial<Preferencias>): void {
    const novas = { ...this.preferencias(), ...mudanca };
    this.preferencias.set(novas);
    this.aplicar(novas);
    try {
      localStorage.setItem(CHAVE, JSON.stringify(novas));
    } catch {
      // Sem armazenamento no navegador, a escolha vale só até recarregar a página.
    }
  }

  private aplicar({ fonte, contraste }: Preferencias): void {
    const raiz = document.documentElement;
    raiz.style.fontSize = `${fonte}%`;
    raiz.classList.toggle('alto-contraste', contraste);
  }
}

function ler(): Preferencias {
  try {
    const lido = JSON.parse(localStorage.getItem(CHAVE) ?? '{}') as Partial<Preferencias>;
    const fonte = Number(lido.fonte);
    return {
      fonte: fonte >= FONTE_MIN && fonte <= FONTE_MAX ? fonte : 100,
      contraste: lido.contraste === true
    };
  } catch {
    return { fonte: 100, contraste: false };
  }
}
