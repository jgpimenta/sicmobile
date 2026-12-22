import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Checklist, ChecklistResumo, ItemChecklist } from './modelos';

/** Avaliação dos envios. A API só aceita de quem criou o checklist. */
@Injectable({ providedIn: 'root' })
export class AvaliacaoApiService {
  private readonly http = inject(HttpClient);
  private readonly url = `${environment.apiUrl}/checklist`;

  listarCriados(): Observable<ChecklistResumo[]> {
    return this.http.get<ChecklistResumo[]>(`${this.url}/criados`);
  }

  aprovar(checklistId: string, itemId: string): Observable<ItemChecklist> {
    return this.http.post<ItemChecklist>(
      `${this.url}/${checklistId}/itens/${itemId}/validar`,
      null
    );
  }

  /** A tarefa volta a pendente, com o motivo, e o executor pode enviar outra foto. */
  recusar(checklistId: string, itemId: string, motivo: string): Observable<ItemChecklist> {
    return this.http.post<ItemChecklist>(
      `${this.url}/${checklistId}/itens/${itemId}/reprovar`,
      { motivo }
    );
  }

  finalizar(checklistId: string): Observable<Checklist> {
    return this.http.post<Checklist>(`${this.url}/${checklistId}/validar-finalizacao`, null);
  }
}
