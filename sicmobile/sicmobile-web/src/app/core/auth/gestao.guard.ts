import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

/** Telas de Admin e Gestão. A API repete essa checagem; aqui é só para não abrir a tela à toa. */
export const gestaoGuard: CanActivateFn = () => {
  const auth = inject(AuthService);
  return auth.ehGestao() || inject(Router).createUrlTree(['/']);
};
