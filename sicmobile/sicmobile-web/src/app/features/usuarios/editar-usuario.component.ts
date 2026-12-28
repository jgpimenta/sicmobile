import { Component, OnInit, inject, signal } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { mensagemDeErroApi } from '../../core/api/mensagem-erro';
import { Perfil, Usuario } from '../../core/api/modelos';
import { UsuarioApiService } from '../../core/api/usuario-api.service';
import { AuthService } from '../../core/auth/auth.service';
import { cpfValido, formatarCpf } from './cpf';
import { DESCRICOES_PERFIS } from './perfis';

/** Cadastro (/usuarios/novo) e edição (/usuarios/:id). */
@Component({
  selector: 'app-editar-usuario',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './editar-usuario.component.html',
  styleUrl: '../checklist/criar-checklist.component.css',
  styles: `
    .ativo { display: flex; align-items: center; gap: 0.5rem; }
    .salvo { max-width: 860px; margin: 0 0 1rem; padding: 0.75rem 1rem; border: 1px solid var(--cor-sucesso); border-radius: 4px; background: var(--cor-sucesso-fundo); }
  `
})
export class EditarUsuarioComponent implements OnInit {
  private readonly api = inject(UsuarioApiService);
  private readonly auth = inject(AuthService);

  readonly id = signal(inject(ActivatedRoute).snapshot.paramMap.get('id'));
  readonly atual = signal<Usuario | null>(null);
  readonly carregando = signal(false);
  readonly salvando = signal(false);
  readonly tentouSalvar = signal(false);
  readonly erroCarga = signal<string | null>(null);
  readonly erroSalvar = signal<string | null>(null);
  /** Nome do último usuário salvo, para a mensagem de confirmação. */
  readonly salvo = signal<string | null>(null);

  /** Só um administrador cadastra outro. A API repete a checagem. */
  readonly perfis = DESCRICOES_PERFIS.filter(
    p => p.perfil !== 'Admin' || this.auth.perfil() === 'Admin'
  );

  readonly form = new FormGroup({
    cpf: new FormControl('', { nonNullable: true, validators: cpfValido }),
    nome: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.pattern(/\S/)]
    }),
    email: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.email]
    }),
    telefone: new FormControl('', { nonNullable: true }),
    perfil: new FormControl<Perfil | ''>('', {
      nonNullable: true,
      validators: Validators.required
    }),
    ativo: new FormControl(true, { nonNullable: true })
  });

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    const id = this.id();
    if (!id) {
      return;
    }
    this.carregando.set(true);
    this.erroCarga.set(null);
    this.api.obter(id).subscribe({
      next: usuario => {
        this.preencher(usuario);
        this.carregando.set(false);
      },
      error: erro => {
        this.erroCarga.set(mensagemDeErroApi(erro));
        this.carregando.set(false);
      }
    });
  }

  formatar(): void {
    const cpf = this.form.controls.cpf;
    cpf.setValue(formatarCpf(cpf.value));
  }

  async salvar(): Promise<void> {
    if (this.salvando()) {
      return;
    }
    this.tentouSalvar.set(true);
    this.erroSalvar.set(null);
    this.salvo.set(null);
    const { ativo, perfil, telefone, ...campos } = this.form.getRawValue();
    if (this.form.invalid || !perfil) {
      this.erroSalvar.set('Revise os campos destacados antes de salvar.');
      return;
    }

    const dados = { ...campos, perfil, telefone: telefone.trim() || undefined };
    const id = this.id();
    this.salvando.set(true);
    try {
      const usuario = await firstValueFrom(
        id ? this.api.atualizar(id, { ...dados, ativo }) : this.api.criar(dados)
      );
      if (id) {
        this.preencher(usuario);
      } else {
        // Limpa o formulário para o próximo cadastro.
        this.form.reset();
      }
      this.tentouSalvar.set(false);
      this.salvo.set(usuario.nome);
      window.scrollTo({ top: 0 });
    } catch (erro) {
      this.erroSalvar.set(mensagemDeErroApi(erro));
    } finally {
      this.salvando.set(false);
    }
  }

  private preencher(usuario: Usuario): void {
    this.atual.set(usuario);
    this.form.setValue({
      cpf: formatarCpf(usuario.cpf),
      nome: usuario.nome,
      email: usuario.email,
      telefone: usuario.telefone ?? '',
      perfil: usuario.perfil,
      ativo: usuario.ativo
    });
    if (usuario.jaAcessou) {
      this.form.controls.cpf.disable();
    }
    if (usuario.ehVoce) {
      this.form.controls.perfil.disable();
      this.form.controls.ativo.disable();
    }
  }
}
