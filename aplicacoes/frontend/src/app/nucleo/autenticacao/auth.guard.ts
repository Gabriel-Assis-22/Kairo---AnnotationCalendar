import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AutenticacaoService } from './autenticacao.service';

export const autenticacaoGuard: CanActivateFn = async () => {
  const auth = inject(AutenticacaoService);
  const router = inject(Router);

  if (!auth.inicializado()) {
    await auth.inicializarSessaoAsync();
  }

  if (auth.estaAutenticado()) {
    return true;
  }

  return router.createUrlTree(['/entrar']);
};
