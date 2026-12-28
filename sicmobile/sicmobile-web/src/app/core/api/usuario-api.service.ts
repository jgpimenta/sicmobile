import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { DadosUsuario, Usuario, UsuarioLista } from './modelos';

@Injectable({ providedIn: 'root' })
export class UsuarioApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/usuario`;

  /** Inclui os inativos. */
  listar(): Observable<UsuarioLista[]> {
    return this.http.get<UsuarioLista[]>(`${this.url}/cadastro`);
  }

  obter(id: string): Observable<Usuario> {
    return this.http.get<Usuario>(`${this.url}/${id}`);
  }

  criar(dados: DadosUsuario): Observable<Usuario> {
    return this.http.post<Usuario>(this.url, dados);
  }

  atualizar(id: string, dados: DadosUsuario & { ativo: boolean }): Observable<Usuario> {
    return this.http.put<Usuario>(`${this.url}/${id}`, dados);
  }
}
