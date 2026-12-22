import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { environment } from '../../../environments/environment';
import { gerarAleatorio, gerarChallenge } from './pkce';

export interface Sessao {
  token: string;
  idToken: string;
  nome: string;
  perfil: string;
}

interface EstadoPkce {
  verifier: string;
  state: string;
  nonce: string;
}

interface RespostaLogin {
  token: string;
  idToken: string;
  nome: string;
  perfil: string;
}

const CHAVE_SESSAO = 'sicgeo.sessao';
const CHAVE_PKCE = 'sicgeo.pkce';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  private readonly _sessao = signal<Sessao | null>(this.lerSessao());
  readonly autenticado = computed(() => this._sessao() !== null);
  readonly nome = computed(() => this._sessao()?.nome ?? '');
  readonly perfil = computed(() => this._sessao()?.perfil ?? '');
  readonly ehGestao = computed(() => ['Admin', 'Gestao'].includes(this.perfil()));

  get token(): string | null {
    return this._sessao()?.token ?? null;
  }

  /** Etapa 1: guarda verifier, state e nonce, e redireciona para o IDP.SP. */
  async iniciarLogin(): Promise<void> {
    const estado: EstadoPkce = {
      verifier: gerarAleatorio(32),
      state: gerarAleatorio(16),
      nonce: gerarAleatorio(16)
    };
    sessionStorage.setItem(CHAVE_PKCE, JSON.stringify(estado));

    const g = environment.govbr;
    const url = new URL(g.authorizationEndpoint);
    url.search = new URLSearchParams({
        response_type: 'code',
        client_id: g.clientId,
        redirect_uri: g.redirectUri,
        scope: g.scope,
        state: estado.state,
        nonce: estado.nonce,
        code_challenge: await gerarChallenge(estado.verifier),
        code_challenge_method: 'S256',
        prompt: 'login'
    }).toString();

    window.location.href = url.toString();
  }


  /** Etapa 2: envia code, verifier, redirect_uri e nonce ao backend, que faz a troca. */
  async concluirLogin(code: string, state: string): Promise<void> {
    const estado = JSON.parse(sessionStorage.getItem(CHAVE_PKCE) ?? 'null') as EstadoPkce | null;
    sessionStorage.removeItem(CHAVE_PKCE);

    if (!estado || estado.state !== state) {
      throw new Error('Sessão de login inválida. Tente entrar novamente.');
    }

    const resp = await firstValueFrom(
      this.http.post<RespostaLogin>(`${environment.apiUrl}/autenticacao/govbr`, {
        code,
        codeVerifier: estado.verifier,
        redirectUri: environment.govbr.redirectUri,
        nonce: estado.nonce
      })
    );

    this.salvarSessao({
        token: resp.token,
        idToken: resp.idToken,
        nome: resp.nome,
        perfil: resp.perfil
    });
  }

/** Logout completo: encerra a sessão do SICGEO e a do IDP.SP. */
    sair(): void {
    const idToken = this._sessao()?.idToken;
    this.encerrarSessaoLocal();

    if (!idToken) {
        this.router.navigateByUrl('/login');
        return;
    }

    const g = environment.govbr;
    const url = new URL(g.endSessionEndpoint);
    url.search = new URLSearchParams({
        id_token_hint: idToken,
        post_logout_redirect_uri: g.postLogoutRedirectUri
    }).toString();

    window.location.href = url.toString();
    }

    /** Apaga apenas a sessão local. Usado quando o token do SICGEO expira. */
    encerrarSessaoLocal(): void {
    sessionStorage.removeItem(CHAVE_SESSAO);
    this._sessao.set(null);
    }

    private salvarSessao(sessao: Sessao): void {
        sessionStorage.setItem(CHAVE_SESSAO, JSON.stringify(sessao));
        this._sessao.set(sessao);
    }

    private lerSessao(): Sessao | null {
        const bruto = sessionStorage.getItem(CHAVE_SESSAO);
        return bruto ? (JSON.parse(bruto) as Sessao) : null;
    }
}