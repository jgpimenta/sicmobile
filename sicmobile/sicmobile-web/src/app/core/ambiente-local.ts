import { isDevMode } from '@angular/core';
import { environment } from '../../environments/environment';

/**
 * Libera os recursos de teste (projeto fictício, foto de arquivo, localização de teste).
 * Só com "ng serve" e com a API deste computador, para nunca gravar em ambiente remoto.
 */
export function ambienteLocal(): boolean {
  return isDevMode() && new URL(environment.apiUrl).hostname === 'localhost';
}
