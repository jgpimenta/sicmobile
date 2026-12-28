import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-callback',
  imports: [RouterLink],
  template: `
    <main class="pagina">
      @if (erro()) {
        <p class="erro" role="alert">{{ erro() }}</p>
        <a routerLink="/login">Voltar ao login</a>
      } @else {
        <p>Concluindo login...</p>
      }
    </main>
  `
})
export class CallbackComponent implements OnInit {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly auth = inject(AuthService);
  readonly erro = signal<string | null>(null);

  async ngOnInit(): Promise<void> {
    const params = this.route.snapshot.queryParamMap;

    if (params.has('error')) {
      this.erro.set('Login cancelado ou não autorizado no Gov.br.');
      return;
    }

    try {
      await this.auth.concluirLogin(params.get('code') ?? '', params.get('state') ?? '');
      await this.router.navigateByUrl('/');
    } catch (e) {
      this.erro.set(mensagemDeErro(e));
    }
  }
}

function mensagemDeErro(e: unknown): string {
  if (e instanceof HttpErrorResponse) {
    if (e.status === 403) {
      return 'Seu CPF não está cadastrado no SIC-MOBILE. Procure a Secretaria de Esportes.';
    }
    if (e.status === 401) {
      return 'Não foi possível validar seu acesso no Gov.br (selo ou token).';
    }
    return 'Erro ao conectar com o servidor. Tente novamente.';
  }
  return e instanceof Error ? e.message : 'Erro inesperado no login.';
}