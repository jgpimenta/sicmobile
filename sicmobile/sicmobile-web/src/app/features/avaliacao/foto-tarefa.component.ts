import { Component, DestroyRef, OnInit, inject, input, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { TarefaApiService } from '../../core/api/tarefa-api.service';

/** Baixa e mostra uma foto enviada. */
@Component({
  selector: 'app-foto-tarefa',
  template: `
    @if (url(); as u) {
      <img class="foto" [src]="u" [alt]="descricao()" />
    } @else if (falhou()) {
      <p class="erro" role="alert">Não foi possível abrir a foto.</p>
      <div class="acoes">
        <button type="button" (click)="baixar()">Tentar de novo</button>
      </div>
    } @else {
      <p>Carregando a foto...</p>
    }
  `,
  styleUrl: '../tarefas/tarefas.css'
})
export class FotoTarefaComponent implements OnInit {
  readonly checklistId = input.required<string>();
  readonly itemId = input.required<string>();
  readonly fotoId = input.required<string>();
  readonly descricao = input.required<string>();

  private readonly api = inject(TarefaApiService);
  private readonly destroyRef = inject(DestroyRef);

  readonly url = signal<string | null>(null);
  readonly falhou = signal(false);

  constructor() {
    this.destroyRef.onDestroy(() => {
      const url = this.url();
      if (url) {
        URL.revokeObjectURL(url);
      }
    });
  }

  ngOnInit(): void {
    this.baixar();
  }

  baixar(): void {
    this.falhou.set(false);
    this.api
      .baixarFoto(this.checklistId(), this.itemId(), this.fotoId())
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: imagem => this.url.set(URL.createObjectURL(imagem)),
        error: () => this.falhou.set(true)
      });
  }
}
