import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Observable, firstValueFrom } from 'rxjs';
import { AvaliacaoApiService } from '../../core/api/avaliacao-api.service';
import { mensagemDeErroApi } from '../../core/api/mensagem-erro';
import { Checklist, ItemChecklist } from '../../core/api/modelos';
import { TarefaApiService } from '../../core/api/tarefa-api.service';
import { IconeComponent } from '../../shared/icone/icone.component';
import { FotoTarefaComponent } from './foto-tarefa.component';

/** Quem criou o checklist aprova ou recusa cada envio e, com tudo aprovado, finaliza. Os demais só consultam. */
@Component({
  selector: 'app-avaliar-checklist',
  imports: [DatePipe, RouterLink, ReactiveFormsModule, IconeComponent, FotoTarefaComponent],
  templateUrl: './avaliar-checklist.component.html',
  styleUrl: '../tarefas/tarefas.css'
})
export class AvaliarChecklistComponent implements OnInit {
  private readonly api = inject(AvaliacaoApiService);
  private readonly tarefas = inject(TarefaApiService);
  private readonly checklistId = inject(ActivatedRoute).snapshot.paramMap.get('id')!;

  readonly checklist = signal<Checklist | null>(null);
  readonly erroCarga = signal<string | null>(null);
  readonly aprovadas = computed(
    () => this.checklist()?.itens.filter(i => i.situacao === 'Validada').length ?? 0
  );
  readonly nomesExecutores = computed(
    () => this.checklist()?.executores.map(e => e.nome).join(', ') || 'nenhum'
  );
  readonly podeFinalizar = computed(() => {
    const total = this.checklist()?.itens.length ?? 0;
    return total > 0 && this.aprovadas() === total;
  });

  readonly enviando = signal(false);
  readonly erro = signal<{ itemId: string; mensagem: string } | null>(null);

  readonly recusandoId = signal<string | null>(null);
  readonly motivo = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(1000)]
  });

  readonly confirmandoFinalizacao = signal(false);
  readonly erroFinalizacao = signal<string | null>(null);

  ngOnInit(): void {
    void this.carregar();
  }

  async carregar(): Promise<void> {
    this.erroCarga.set(null);
    try {
      this.checklist.set(await firstValueFrom(this.tarefas.obterChecklist(this.checklistId)));
    } catch (erro) {
      this.erroCarga.set(mensagemDeErroApi(erro));
    }
  }

  abrirRecusa(item: ItemChecklist): void {
    this.erro.set(null);
    this.motivo.reset();
    this.recusandoId.set(item.id);
  }

  cancelarRecusa(): void {
    this.erro.set(null);
    this.recusandoId.set(null);
  }

  async aprovar(item: ItemChecklist): Promise<void> {
    await this.avaliar(item, this.api.aprovar(this.checklistId, item.id));
  }

  async recusar(item: ItemChecklist): Promise<void> {
    if (this.motivo.invalid) {
      this.erro.set({ itemId: item.id, mensagem: 'Escreva o motivo da recusa.' });
      return;
    }
    await this.avaliar(
      item,
      this.api.recusar(this.checklistId, item.id, this.motivo.value.trim())
    );
  }

  async finalizar(): Promise<void> {
    this.enviando.set(true);
    this.erroFinalizacao.set(null);
    try {
      this.checklist.set(await firstValueFrom(this.api.finalizar(this.checklistId)));
    } catch (erro) {
      this.erroFinalizacao.set(mensagemDeErroApi(erro));
      // Alguém incluiu uma tarefa ou já finalizou: mostra a situação atual.
      await this.carregar();
    } finally {
      this.confirmandoFinalizacao.set(false);
      this.enviando.set(false);
    }
  }

  private async avaliar(item: ItemChecklist, envio: Observable<ItemChecklist>): Promise<void> {
    this.enviando.set(true);
    this.erro.set(null);
    try {
      const atualizado = await firstValueFrom(envio);
      this.checklist.update(
        c => c && { ...c, itens: c.itens.map(i => (i.id === atualizado.id ? atualizado : i)) }
      );
      this.recusandoId.set(null);
    } catch (erro) {
      this.erro.set({ itemId: item.id, mensagem: mensagemDeErroApi(erro) });
      // A situação mudou desde que a tela foi aberta: mostra a atual.
      if (erro instanceof HttpErrorResponse && erro.status === 409) {
        this.recusandoId.set(null);
        await this.carregar();
      }
    } finally {
      this.enviando.set(false);
    }
  }
}
