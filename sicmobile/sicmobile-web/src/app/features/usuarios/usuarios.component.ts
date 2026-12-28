import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { mensagemDeErroApi } from '../../core/api/mensagem-erro';
import { UsuarioLista } from '../../core/api/modelos';
import { UsuarioApiService } from '../../core/api/usuario-api.service';
import { normalizar } from '../../shared/normalizar';
import { NOMES_PERFIS } from './perfis';

@Component({
  selector: 'app-usuarios',
  imports: [RouterLink],
  template: `
    <main class="pagina">
      <h1>Usuários</h1>
      @if (erro()) {
        <p class="erro" role="alert">{{ erro() }}</p>
        <button type="button" (click)="carregar()">Tentar de novo</button>
      } @else if (usuarios()) {
        <div class="acoes">
          <button type="button" class="principal" routerLink="/usuarios/novo">Cadastrar usuário</button>
          <input
            #campoBusca
            type="search"
            placeholder="Buscar por nome ou e-mail"
            aria-label="Buscar usuário"
            [value]="busca()"
            (input)="busca.set(campoBusca.value)"
          />
        </div>
        @if (filtrados().length) {
          <div class="painel">
            <h2>Quem pode entrar no sistema</h2>
            <table>
              <thead>
                <tr>
                  <th scope="col">Nome</th>
                  <th scope="col">CPF</th>
                  <th scope="col">Perfil</th>
                  <th scope="col">Situação</th>
                </tr>
              </thead>
              <tbody>
                @for (u of filtrados(); track u.id) {
                  <tr>
                    <td class="nome">
                      @if (u.podeEditar) {
                        <a [routerLink]="['/usuarios', u.id]">{{ u.nome }}</a>
                      } @else {
                        <strong>{{ u.nome }}</strong>
                      }
                      <small>{{ u.email }}</small>
                    </td>
                    <td data-rotulo="CPF: ">{{ u.cpfMascarado }}</td>
                    <td data-rotulo="Perfil: ">{{ nomesPerfis[u.perfil] }}</td>
                    <td>
                      @if (!u.ativo) {
                        <span class="etiqueta">Inativo</span>
                      } @else if (u.jaAcessou) {
                        <span class="etiqueta sucesso">Ativo</span>
                      } @else {
                        <span class="etiqueta info">Ainda não acessou</span>
                      }
                    </td>
                  </tr>
                }
              </tbody>
            </table>
          </div>
        } @else {
          <p>Nenhum usuário encontrado.</p>
        }
      } @else {
        <p>Carregando...</p>
      }
    </main>
  `,
  styleUrl: '../avaliacao/avaliacoes.component.css',
  styles: `
    .acoes { display: flex; flex-wrap: wrap; gap: 0.75rem; margin-bottom: 1.25rem; }
    .acoes input { flex: 1 1 240px; max-width: 420px; }
    .nome strong { color: var(--cor-titulo); font-weight: 600; }
  `
})
export class UsuariosComponent implements OnInit {
  private readonly api = inject(UsuarioApiService);

  readonly nomesPerfis = NOMES_PERFIS;
  readonly usuarios = signal<UsuarioLista[] | null>(null);
  readonly erro = signal<string | null>(null);
  readonly busca = signal('');
  readonly filtrados = computed(() => {
    const termo = normalizar(this.busca());
    return (this.usuarios() ?? []).filter(u => normalizar(`${u.nome} ${u.email}`).includes(termo));
  });

  ngOnInit(): void {
    this.carregar();
  }

  carregar(): void {
    this.erro.set(null);
    this.api.listar().subscribe({
      next: lista => this.usuarios.set(lista),
      error: erro => this.erro.set(mensagemDeErroApi(erro))
    });
  }
}
