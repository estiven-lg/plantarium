import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthServices } from '@features/auth/services/auth.service';
import { environment } from 'src/environments/environment';

export const apiInterceptor: HttpInterceptorFn = (req, next) => {
  const url = req.url.startsWith('http') ? req.url : `${environment.apiUrl}${req.url}`;
  const auth = inject(AuthServices);
  const token = auth.token();

  const setHeaders: Record<string, string> = {
    'X-App-Name': 'Plantarium-Web',
    'Accept-Language': 'es-GT',
  };

  if (token) {
    setHeaders['Authorization'] = `Bearer ${token}`;
  }

  const modifiedReq = req.clone({
    url,
    setHeaders,
  });

  return next(modifiedReq);
};
