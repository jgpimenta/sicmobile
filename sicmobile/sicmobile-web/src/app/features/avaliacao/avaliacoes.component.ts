import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AvaliacaoApiService } from '../../core/api/avaliacao-api.service';
import { mensagemDeErroApi } from '../../core/api/mensagem-erro';
import { ChecklistResumo } from '../../core/api/modelos';

@Component({
  selector: 'app-avaliacoes',
  imports: [DatePipe, RouterLink],
  template: `
    <main class="pagina">
      <h1>Avaliar envios</h1>
      @if (erro()) {
        <p class="erro" role="alert">{{ erro() }}</p>
        <button type="button" (click)="carregar()">Tentar de novo</button>
      } @else if (checklists(); as lista) {
        @for (c of lista; track c.id) {
          <a class="cartao" [routerLink]="['/avaliacoes', c.id]">
            <strong>{{ c.nome }}</strong>
            <span>{{ c.tituloProjeto }}</span>
            @if (c.dataEntrega) {
              <span>Entrega: {{ c.dataEntrega | date: 'dd/MM/yyyy' }}</span>
            }
            <span>{{ c.qtdValidados }} de {{ c.qtdItens }} tarefas aprovadas</span>
            @if (c.situacao === 'Validado') {
              <span>Finalizado</span>
            } @else if (c.qtdConcluidos > c.qtdValidados) {
              <strong>Aguardando sua avaliação: {{ c.qtdConcluidos - c.qtdValidados }}</strong>
            } @else if (c.qtdValidados === c.qtdItens) {
              <strong>Pronto para finalizar</strong>
            }
          </a>
        } @empty {
          <p>Você ainda não criou nenhum checklist.</p>
        }
      } @else {
        <p>Carregando...</p>
      }
    </main>
  `,
  styleUrl: '../tarefas/tarefas.css'
})
export class AvaliacoesComponent implements OnInit {
  private readonly api = inject(AvaliacaoApiService);

  readonly checklists = signal<ChecklistResumo[] | null>(null);
  readonly erro = signal<string | null>(null);

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.erro.set(null);
    this.api.listarCriados().subscribe({
      next: lista => this.checklists.set(lista),
      error: erro => this.erro.set(mensagemDeErroApi(erro))
    });
  }
}
