import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { mensagemDeErroApi } from '../../core/api/mensagem-erro';
import { ChecklistResumo } from '../../core/api/modelos';
import { TarefaApiService } from '../../core/api/tarefa-api.service';
import { IconeComponent } from '../../shared/icone/icone.component';

@Component({
  selector: 'app-minhas-tarefas',
  imports: [DatePipe, RouterLink, IconeComponent],
  template: `
    <main class="pagina">
      <h1>Minhas tarefas</h1>
      @if (erro()) {
        <p class="erro" role="alert">{{ erro() }}</p>
        <button type="button" (click)="carregar()">Tentar de novo</button>
      } @else if (checklists(); as lista) {
        <div class="grade">
          @for (c of lista; track c.id) {
            <a class="cartao" [routerLink]="['/tarefas', c.id]">
              <strong class="titulo">{{ c.nome }} <app-icone nome="avancar" /></strong>
              <span>{{ c.tituloProjeto }}</span>
              @if (c.dataEntrega) {
                <span class="entrega">
                  <app-icone nome="calendario" /> Entrega: {{ c.dataEntrega | date: 'dd/MM/yyyy' }}
                </span>
              }
              <span class="andamento">
                {{ c.qtdConcluidos }} de {{ c.qtdItens }} tarefas concluídas
                <span class="barra" [class.completa]="c.qtdConcluidos === c.qtdItens">
                  <span [style.width.%]="c.qtdItens ? (c.qtdConcluidos / c.qtdItens) * 100 : 0"></span>
                </span>
              </span>
            </a>
          } @empty {
            <p>Nenhum checklist atribuído a você no momento.</p>
          }
        </div>
      } @else {
        <p>Carregando...</p>
      }
    </main>
  `,
  styleUrl: './tarefas.css'
})
export class MinhasTarefasComponent implements OnInit {
  private readonly api = inject(TarefaApiService);

  readonly checklists = signal<ChecklistResumo[] | null>(null);
  readonly erro = signal<string | null>(null);

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.erro.set(null);
    this.api.listarMeusChecklists().subscribe({
      next: lista => this.checklists.set(lista),
      error: erro => this.erro.set(mensagemDeErroApi(erro))
    });
  }
}
