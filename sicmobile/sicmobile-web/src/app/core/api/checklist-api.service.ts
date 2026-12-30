import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { AtualizarChecklist, Checklist, CriarChecklist, Projeto, UsuarioResumo } from './modelos';

@Injectable({ providedIn: 'root' })
export class ChecklistApiService {
  private readonly http = inject(HttpClient);

  listarProjetos(): Observable<Projeto[]> {
    return this.http.get<Projeto[]>(`${environment.apiUrl}/projeto/meus`);
  }

  criarProjeto(numeroProcesso: string, objeto: string): Observable<Projeto> {
    return this.http.post<Projeto>(`${environment.apiUrl}/projeto`, { numeroProcesso, objeto });
  }

  listarUsuarios(): Observable<UsuarioResumo[]> {
    return this.http.get<UsuarioResumo[]>(`${environment.apiUrl}/usuario`);
  }

  criarChecklist(dados: CriarChecklist): Observable<Checklist> {
    return this.http.post<Checklist>(`${environment.apiUrl}/checklist`, dados);
  }

  obterChecklist(id: string): Observable<Checklist> {
    return this.http.get<Checklist>(`${environment.apiUrl}/checklist/${id}`);
  }

  atualizarChecklist(id: string, dados: AtualizarChecklist): Observable<Checklist> {
    return this.http.put<Checklist>(`${environment.apiUrl}/checklist/${id}`, dados);
  }
}
