import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { AvaliacaoApiService } from '../../core/api/avaliacao-api.service';
import { mensagemDeErroApi } from '../../core/api/mensagem-erro';
import { ChecklistResumo } from '../../core/api/modelos';
import { normalizar } from '../../shared/normalizar';
import { CRIADOS_POR_VOCE, FiltrosAvaliacoes, SITUACOES, SituacaoAvaliacao, situacaoDe } from './filtros-avaliacoes';

@Component({
  selector: 'app-avaliacoes',
  imports: [DatePipe, RouterLink],
  template: `
    <main class="pagina">
      <h1>Listagem de checklist</h1>
      @if (erro()) {
        <p class="erro" role="alert">{{ erro() }}</p>
        <button type="button" (click)="carregar()">Tentar de novo</button>
      } @else if (checklists(); as lista) {
        <div class="filtros">
          <label class="busca">
            Buscar
            <input
              #campoBusca
              type="search"
              placeholder="Nome, código, projeto ou quem criou"
              [value]="filtros.busca()"
              (input)="filtros.busca.set(campoBusca.value)"
            />
          </label>
          <label>
            Criado por
            <select #campoCriador (change)="filtros.criador.set(campoCriador.value)">
              <option [value]="criadosPorVoce" [selected]="filtros.criador() === criadosPorVoce">Você</option>
              <option value="" [selected]="filtros.criador() === ''">Todos</option>
              @for (c of outrosCriadores(); track c.id) {
                <option [value]="c.id" [selected]="filtros.criador() === c.id">{{ c.nome }}</option>
              }
            </select>
          </label>
          <label>
            Situação
            <select #campoSituacao (change)="filtrarSituacao(campoSituacao.value)">
              <option value="" [selected]="filtros.situacao() === ''">Todas</option>
              @for (s of situacoes; track s.valor) {
                <option [value]="s.valor" [selected]="filtros.situacao() === s.valor">{{ s.nome }}</option>
              }
            </select>
          </label>
        </div>
        @if (filtrados().length) {
          <div class="painel">
            <h2>Checklists encontrados: {{ filtrados().length }}</h2>
            <table>
              <thead>
                <tr>
                  <th scope="col">Checklist</th>
                  <th scope="col">Projeto</th>
                  <th scope="col">Criado por</th>
                  <th scope="col">Entrega</th>
                  <th scope="col">Aprovadas</th>
                  <th scope="col">Situação</th>
                </tr>
              </thead>
              <tbody>
                @for (c of filtrados(); track c.id) {
                  <tr>
                    <td class="nome">
                      <a [routerLink]="['/avaliacoes', c.id]">{{ c.nome }}</a>
                      <small>{{ c.codigo }}</small>
                    </td>
                    <td>{{ c.tituloProjeto }}</td>
                    <td class="criador" data-rotulo="Criado por: ">
                      {{ c.criadoPorVoce ? 'Você' : (c.nomeCriador ?? 'Sem registro') }}
                    </td>
                    <td data-rotulo="Entrega: ">
                      {{ c.dataEntrega ? (c.dataEntrega | date: 'dd/MM/yyyy') : 'Sem data' }}
                    </td>
                    <td data-rotulo="Aprovadas: ">{{ c.qtdValidados }} de {{ c.qtdItens }}</td>
                    <td>
                      @switch (situacaoDe(c)) {
                        @case ('finalizado') {
                          <span class="etiqueta">Finalizado</span>
                        }
                        @case ('avaliar') {
                          <span class="etiqueta aviso">
                            Aguardando {{ c.criadoPorVoce ? 'sua avaliação' : 'avaliação' }}:
                            {{ c.qtdConcluidos - c.qtdValidados }}
                          </span>
                        }
                        @case ('pronto') {
                          <span class="etiqueta sucesso">Pronto para finalizar</span>
                        }
                        @default {
                          <span class="etiqueta info">Aguardando envios</span>
                        }
                      }
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        } @else if (nenhumSeu()) {
          <p>Você ainda não criou nenhum checklist.</p>
          @if (lista.length) {
            <button type="button" (click)="filtros.criador.set('')">Ver os de todos</button>
          }
        } @else {
          <p>Nenhum checklist encontrado com esses filtros.</p>
          <button type="button" (click)="filtros.limpar()">Limpar filtros</button>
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
  readonly filtros = inject(FiltrosAvaliacoes);

  readonly criadosPorVoce = CRIADOS_POR_VOCE;
  readonly situacoes = SITUACOES;
  readonly situacaoDe = situacaoDe;

  readonly checklists = signal<ChecklistResumo[] | null>(null);
  readonly erro = signal<string | null>(null);

  readonly outrosCriadores = computed(() => {
    const nomes = new Map<string, string>();
    for (const c of this.checklists() ?? []) {
      if (c.criadoPorId && !c.criadoPorVoce) {
        nomes.set(c.criadoPorId, c.nomeCriador ?? '');
      }
    }
    return [...nomes]
      .map(([id, nome]) => ({ id, nome }))
      .sort((a, b) => a.nome.localeCompare(b.nome, 'pt-BR'));
  });
  readonly filtrados = computed(() => {
    const termo = normalizar(this.filtros.busca());
    const criador = this.filtros.criador();
    const situacao = this.filtros.situacao();
    return (this.checklists() ?? []).filter(
      c =>
        (!criador || (criador === CRIADOS_POR_VOCE ? c.criadoPorVoce : c.criadoPorId === criador)) &&
        (!situacao || situacaoDe(c) === situacao) &&
        normalizar(`${c.nome} ${c.codigo} ${c.tituloProjeto} ${c.nomeCriador ?? ''}`).includes(termo)
    );
  });
  readonly nenhumSeu = computed(
    () =>
      this.filtros.criador() === CRIADOS_POR_VOCE && !this.checklists()?.some(c => c.criadoPorVoce)
  );

  ngOnInit(): void {
    this.carregar();
  }

  filtrarSituacao(valor: string): void {
    this.filtros.situacao.set(valor as SituacaoAvaliacao | '');
  }

  carregar(): void {
    this.erro.set(null);
    this.api.listar().subscribe({
      next: lista => this.checklists.set(lista),
      error: erro => this.erro.set(mensagemDeErroApi(erro))
    });
  }
}
