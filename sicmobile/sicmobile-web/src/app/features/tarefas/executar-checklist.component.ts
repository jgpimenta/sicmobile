import { DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { FormControl, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Observable, firstValueFrom } from 'rxjs';
import { mensagemDeErroApi } from '../../core/api/mensagem-erro';
import { Checklist, FotoCapturada, ItemChecklist } from '../../core/api/modelos';
import { TarefaApiService } from '../../core/api/tarefa-api.service';
import { IconeComponent } from '../../shared/icone/icone.component';
import { CapturaFotoComponent } from './captura-foto.component';

@Component({
  selector: 'app-executar-checklist',
  imports: [DatePipe, RouterLink, ReactiveFormsModule, IconeComponent, CapturaFotoComponent],
  templateUrl: './executar-checklist.component.html',
  styleUrl: './tarefas.css'
})
export class ExecutarChecklistComponent implements OnInit, OnDestroy {
  private readonly api = inject(TarefaApiService);
  private readonly checklistId = inject(ActivatedRoute).snapshot.paramMap.get('id')!;

  readonly checklist = signal<Checklist | null>(null);
  readonly erroCarga = signal<string | null>(null);
  readonly concluidas = computed(
    () => this.checklist()?.itens.filter(i => i.situacao !== 'Pendente').length ?? 0
  );

  /** Tarefa em execução: uma por vez. */
  readonly aberta = signal<{ itemId: string; modo: 'foto' | 'justificativa' } | null>(null);
  readonly enviando = signal(false);
  readonly erro = signal<{ itemId: string; mensagem: string } | null>(null);
  readonly justificativa = new FormControl('', {
    nonNullable: true,
    validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(2000)]
  });
  private justificativaId = '';

  /** Endereços locais das fotos já baixadas, por item. */
  readonly fotos = signal<Readonly<Record<string, string>>>({});
  private destruido = false;

  ngOnInit(): void {
    void this.carregar();
  }

  ngOnDestroy(): void {
    this.destruido = true;
    Object.values(this.fotos()).forEach(url => URL.revokeObjectURL(url));
  }

  async carregar(): Promise<void> {
    this.erroCarga.set(null);
    try {
      this.checklist.set(await firstValueFrom(this.api.obterChecklist(this.checklistId)));
    } catch (erro) {
      this.erroCarga.set(mensagemDeErroApi(erro));
    }
  }

  abrir(itemId: string, modo: 'foto' | 'justificativa'): void {
    this.erro.set(null);
    this.justificativa.reset();
    this.justificativaId = crypto.randomUUID();
    this.aberta.set({ itemId, modo });
  }

  fechar(): void {
    this.erro.set(null);
    this.aberta.set(null);
  }

  async enviarFoto(item: ItemChecklist, foto: FotoCapturada): Promise<void> {
    const atualizado = await this.concluir(
      item,
      this.api.enviarFoto(this.checklistId, item.id, foto)
    );
    if (atualizado) {
      await this.verFoto(atualizado);
    }
  }

  async enviarJustificativa(item: ItemChecklist): Promise<void> {
    if (this.justificativa.invalid) {
      this.erro.set({ itemId: item.id, mensagem: 'Escreva a justificativa.' });
      return;
    }
    await this.concluir(
      item,
      this.api.registrarNaoExecutada(
        this.checklistId,
        item.id,
        this.justificativaId,
        this.justificativa.value.trim()
      )
    );
  }

  async verFoto(item: ItemChecklist): Promise<void> {
    const foto = item.execucao?.fotos[0];
    if (!foto) {
      return;
    }
    this.erro.set(null);
    try {
      const imagem = await firstValueFrom(
        this.api.baixarFoto(this.checklistId, item.id, foto.id)
      );
      if (!this.destruido && !this.fotos()[item.id]) {
        this.fotos.update(f => ({ ...f, [item.id]: URL.createObjectURL(imagem) }));
      }
    } catch {
      this.erro.set({ itemId: item.id, mensagem: 'Não foi possível abrir a foto.' });
    }
  }

  private async concluir(
    item: ItemChecklist,
    envio: Observable<ItemChecklist>
  ): Promise<ItemChecklist | null> {
    if (this.enviando()) {
      return null;
    }
    this.enviando.set(true);
    this.erro.set(null);
    try {
      const atualizado = await firstValueFrom(envio);
      this.checklist.update(
        c => c && { ...c, itens: c.itens.map(i => (i.id === atualizado.id ? atualizado : i)) }
      );
      this.aberta.set(null);
      return atualizado;
    } catch (erro) {
      this.erro.set({ itemId: item.id, mensagem: mensagemDeErroApi(erro) });
      // Outro executor concluiu antes: mostra a execução dele no lugar da câmera.
      if (erro instanceof HttpErrorResponse && erro.status === 409) {
        this.aberta.set(null);
        await this.carregar();
      }
      return null;
    } finally {
      this.enviando.set(false);
    }
  }
}
