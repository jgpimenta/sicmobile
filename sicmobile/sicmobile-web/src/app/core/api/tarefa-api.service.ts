import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Checklist, ChecklistResumo, FotoCapturada, ItemChecklist } from './modelos';

@Injectable({ providedIn: 'root' })
export class TarefaApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/checklist`;

  listarMeusChecklists(): Observable<ChecklistResumo[]> {
    return this.http.get<ChecklistResumo[]>(`${this.url}/meus`);
  }

  obterChecklist(id: string): Observable<Checklist> {
    return this.http.get<Checklist>(`${this.url}/${id}`);
  }

  enviarFoto(checklistId: string, itemId: string, foto: FotoCapturada): Observable<ItemChecklist> {
    const corpo = new FormData();
    corpo.append('clientId', foto.clientId);
    corpo.append('arquivo', foto.arquivo, 'foto');
    corpo.append('latitude', String(foto.latitude));
    corpo.append('longitude', String(foto.longitude));
    return this.http.post<ItemChecklist>(`${this.url}/${checklistId}/itens/${itemId}/foto`, corpo);
  }

  registrarNaoExecutada(
    checklistId: string,
    itemId: string,
    clientId: string,
    justificativa: string
  ): Observable<ItemChecklist> {
    return this.http.post<ItemChecklist>(
      `${this.url}/${checklistId}/itens/${itemId}/nao-executada`,
      { clientId, justificativa }
    );
  }

  /** A foto exige login, por isso é baixada aqui e não por um endereço direto na tag img. */
  baixarFoto(checklistId: string, itemId: string, fotoId: string): Observable<Blob> {
    return this.http.get(`${this.url}/${checklistId}/itens/${itemId}/fotos/${fotoId}`, {
      responseType: 'blob'
    });
  }
}
