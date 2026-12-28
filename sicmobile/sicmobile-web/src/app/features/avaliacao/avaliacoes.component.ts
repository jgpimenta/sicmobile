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
        @if (lista.length) {
          <div class="painel">
            <h2>Checklists criados por você</h2>
            <table>
              <thead>
                <tr>
                  <th scope="col">Checklist</th>
                  <th scope="col">Projeto</th>
                  <th scope="col">Entrega</th>
                  <th scope="col">Aprovadas</th>
                  <th scope="col">Situação</th>
                </tr>
              </thead>
              <tbody>
                @for (c of lista; track c.id) {
                  <tr>
                    <td class="nome">
                      <a [routerLink]="['/avaliacoes', c.id]">{{ c.nome }}</a>
                      <small>{{ c.codigo }}</small>
                    </td>
                    <td>{{ c.tituloProjeto }}</td>
                    <td data-rotulo="Entrega: ">
                      {{ c.dataEntrega ? (c.dataEntrega | date: 'dd/MM/yyyy') : 'Sem data' }}
                    </td>
                    <td data-rotulo="Aprovadas: ">{{ c.qtdValidados }} de {{ c.qtdItens }}</td>
                    <td>
                      @if (c.situacao === 'Validado') {
                        <span class="etiqueta">Finalizado</span>
                      } @else if (c.qtdConcluidos > c.qtdValidados) {
                        <span class="etiqueta aviso">
                          Aguardando sua avaliação: {{ c.qtdConcluidos - c.qtdValidados }}
                        </span>
                      } @else if (c.qtdItens > 0 && c.qtdValidados === c.qtdItens) {
                        <span class="etiqueta sucesso">Pronto para finalizar</span>
                      } @else {
                        <span class="etiqueta info">Aguardando envios</span>
                      }
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        } @else {
          <p>Você ainda não criou nenhum checklist.</p>
        }
      } @else {
        <p>Carregando...</p>
      }
    </main>
  `,
  styleUrl: './avaliacoes.component.css'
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
