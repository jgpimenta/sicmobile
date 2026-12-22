import { DatePipe } from '@angular/common';
import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { FormArray, FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { firstValueFrom, forkJoin } from 'rxjs';
import { ChecklistApiService } from '../../core/api/checklist-api.service';
import { mensagemDeErroApi } from '../../core/api/mensagem-erro';
import { Checklist, GrupoItem, Projeto, UsuarioResumo } from '../../core/api/modelos';
import { ambienteLocal } from '../../core/ambiente-local';
import { PROJETO_FICTICIO } from './projeto-ficticio';

/** Valor da opção do projeto fictício enquanto ele ainda não existe no banco. */
const FICTICIO_A_CRIAR = 'ficticio';

@Component({
  selector: 'app-criar-checklist',
  imports: [ReactiveFormsModule, DatePipe],
  templateUrl: './criar-checklist.component.html',
  styleUrl: './criar-checklist.component.css'
})
export class CriarChecklistComponent implements OnInit {
  private readonly api = inject(ChecklistApiService);

  readonly hoje = hojeEmBrasilia();
  readonly ficticioACriar = FICTICIO_A_CRIAR;
  readonly tituloFicticio = PROJETO_FICTICIO.objeto;

  readonly carregando = signal(true);
  readonly salvando = signal(false);
  readonly tentouSalvar = signal(false);
  readonly erroCarga = signal<string | null>(null);
  readonly erroSalvar = signal<string | null>(null);
  readonly criado = signal<Checklist | null>(null);

  readonly projetos = signal<Projeto[]>([]);
  readonly mostrarFicticioACriar = computed(
    () => ambienteLocal() && !this.projetos().some(ehFicticio)
  );

  readonly usuarios = signal<UsuarioResumo[]>([]);
  readonly busca = signal('');
  readonly selecionados = signal<ReadonlySet<string>>(new Set());
  readonly usuariosFiltrados = computed(() => {
    const termo = normalizar(this.busca());
    return this.usuarios().filter(u => normalizar(`${u.nome} ${u.email}`).includes(termo));
  });

  readonly form = new FormGroup({
    projetoId: new FormControl('', { nonNullable: true, validators: Validators.required }),
    nome: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(200)]
    }),
    dataEntrega: new FormControl('', { nonNullable: true, validators: Validators.required }),
    itens: new FormArray([novoItem()])
  });

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.carregando.set(true);
    this.erroCarga.set(null);

    forkJoin({
      projetos: this.api.listarProjetos(),
      usuarios: this.api.listarUsuarios()
    }).subscribe({
      next: ({ projetos, usuarios }) => {
        this.projetos.set(projetos);
        this.usuarios.set(usuarios);
        this.selecionarFicticio();
        this.carregando.set(false);
      },
      error: erro => {
        this.erroCarga.set(mensagemDeErroApi(erro));
        this.carregando.set(false);
      }
    });
  }

  adicionarItem(): void {
    this.form.controls.itens.push(novoItem());
  }

  removerItem(indice: number): void {
    this.form.controls.itens.removeAt(indice);
  }

  alternarExecutor(id: string): void {
    const novos = new Set(this.selecionados());
    if (!novos.delete(id)) {
      novos.add(id);
    }
    this.selecionados.set(novos);
  }

  dataInvalida(): boolean {
    const data = this.form.controls.dataEntrega.value;
    return !data || data < this.hoje;
  }

  async salvar(): Promise<void> {
    if (this.salvando()) {
      return;
    }
    this.tentouSalvar.set(true);
    this.erroSalvar.set(null);
    if (this.form.invalid || this.dataInvalida() || this.selecionados().size === 0) {
      this.erroSalvar.set('Revise os campos destacados antes de salvar.');
      return;
    }

    this.salvando.set(true);
    try {
      const dados = this.form.getRawValue();
      this.criado.set(
        await firstValueFrom(
          this.api.criarChecklist({
            projetoId: await this.obterProjetoId(dados.projetoId),
            nome: dados.nome.trim(),
            dataEntrega: dados.dataEntrega,
            executoresIds: [...this.selecionados()],
            itens: dados.itens.map(i => ({ grupo: i.grupo, pergunta: i.pergunta.trim() }))
          })
        )
      );
    } catch (erro) {
      this.erroSalvar.set(mensagemDeErroApi(erro));
    } finally {
      this.salvando.set(false);
    }
  }

  criarOutro(): void {
    this.form.controls.itens.clear();
    this.form.controls.itens.push(novoItem());
    this.form.reset();
    this.selecionarFicticio();
    this.selecionados.set(new Set());
    this.busca.set('');
    this.tentouSalvar.set(false);
    this.criado.set(null);
  }

  /** Na primeira vez, cria o projeto fictício. Depois ele já vem na lista e é reaproveitado. */
  private async obterProjetoId(projetoId: string): Promise<string> {
    if (projetoId !== FICTICIO_A_CRIAR) {
      return projetoId;
    }
    const projeto = await firstValueFrom(
      this.api.criarProjeto(PROJETO_FICTICIO.numeroProcesso, PROJETO_FICTICIO.objeto)
    );
    this.projetos.update(lista => [...lista, projeto]);
    this.form.controls.projetoId.setValue(projeto.id);
    return projeto.id;
  }

  private selecionarFicticio(): void {
    if (ambienteLocal()) {
      this.form.controls.projetoId.setValue(
        this.projetos().find(ehFicticio)?.id ?? FICTICIO_A_CRIAR
      );
    }
  }
}

function novoItem() {
  return new FormGroup({
    pergunta: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/), Validators.maxLength(1000)]
    }),
    grupo: new FormControl<GrupoItem>('NaoCritico', { nonNullable: true })
  });
}

function ehFicticio(projeto: Projeto): boolean {
  return projeto.numeroProcesso === PROJETO_FICTICIO.numeroProcesso;
}

/** Sem acentos e em minúsculas, para a busca. */
function normalizar(texto: string): string {
  return texto.normalize('NFD').replace(/\p{M}/gu, '').trim().toLowerCase();
}

/** AAAA-MM-DD, o mesmo critério de "hoje" que a API usa. */
function hojeEmBrasilia(): string {
  return new Intl.DateTimeFormat('en-CA', { timeZone: 'America/Sao_Paulo' }).format(new Date());
}
