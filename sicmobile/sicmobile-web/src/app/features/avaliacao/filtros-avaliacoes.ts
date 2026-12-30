import { Injectable, signal } from '@angular/core';
import { ChecklistResumo } from '../../core/api/modelos';

export type SituacaoAvaliacao = 'avaliar' | 'pronto' | 'envios' | 'finalizado';

export const SITUACOES: { valor: SituacaoAvaliacao; nome: string }[] = [
  { valor: 'avaliar', nome: 'Aguardando avaliação' },
  { valor: 'pronto', nome: 'Pronto para finalizar' },
  { valor: 'envios', nome: 'Aguardando envios' },
  { valor: 'finalizado', nome: 'Finalizado' }
];

export const CRIADOS_POR_VOCE = 'voce';

export function situacaoDe(c: ChecklistResumo): SituacaoAvaliacao {
  if (c.situacao === 'Validado') {
    return 'finalizado';
  }
  if (c.qtdConcluidos > c.qtdValidados) {
    return 'avaliar';
  }
  return c.qtdItens > 0 && c.qtdValidados === c.qtdItens ? 'pronto' : 'envios';
}

/** Filtros da lista de checklists. Ficam fora da tela para continuarem valendo ao abrir um checklist e voltar. */
@Injectable({ providedIn: 'root' })
export class FiltrosAvaliacoes {
  readonly busca = signal('');
  /** CRIADOS_POR_VOCE, o id de quem criou ou vazio para todos. */
  readonly criador = signal(CRIADOS_POR_VOCE);
  readonly situacao = signal<SituacaoAvaliacao | ''>('');

  limpar(): void {
    this.busca.set('');
    this.criador.set('');
    this.situacao.set('');
  }
}
