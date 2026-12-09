import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, from, switchMap, throwError } from 'rxjs';
import { gerarUuid } from '../../compartilhado/utilitarios/utilitarios';
import { AutenticacaoService } from '../autenticacao/autenticacao.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AutenticacaoService);
  const ehRotaAutenticacao =
    req.url.includes('/autenticacao/login') ||
    req.url.includes('/autenticacao/registrar') ||
    req.url.includes('/autenticacao/renovar') ||
    req.url.includes('/autenticacao/recuperar-senha');

  const token = auth.obterAccessToken();
  let headers = req.headers.set('X-Correlation-Id', gerarUuid().replace(/-/g, ''));

  if (token && !ehRotaAutenticacao) {
    headers = headers.set('Authorization', `Bearer ${token}`);
  }

  const requisicaoComCabecalhos = req.clone({ headers, withCredentials: true });

  return next(requisicaoComCabecalhos).pipe(
    catchError((erro: HttpErrorResponse) => {
      if (erro.status === 401 && !ehRotaAutenticacao && !req.headers.has('X-Kairo-Tentativa-Refresh')) {
        return from(auth.tentarRenovarSessaoAsync()).pipe(
          switchMap((renovou) => {
            if (!renovou) {
              return throwError(() => erro);
            }

            const novoToken = auth.obterAccessToken();
            const novaReq = requisicaoComCabecalhos.clone({
              headers: requisicaoComCabecalhos.headers
                .set('Authorization', novoToken ? `Bearer ${novoToken}` : '')
                .set('X-Kairo-Tentativa-Refresh', '1')
            });
            return next(novaReq);
          })
        );
      }

      return throwError(() => erro);
    })
  );
};
