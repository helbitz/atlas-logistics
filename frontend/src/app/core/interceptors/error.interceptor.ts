import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';
import { catchError, throwError, switchMap, of, from } from 'rxjs';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);

  return next(req).pipe(
    catchError((error) => {
      if (error.status === 401 && !req.url.includes('/api/auth/')) {
        return from(auth.refresh().catch(() => false)).pipe(
          switchMap((refreshed) => {
            if (refreshed && auth.token()) {
              const cloned = req.clone({
                headers: req.headers.set('Authorization', 'Bearer ' + auth.token()),
              });
              return next(cloned).pipe(
                catchError(() => {
                  auth.logout();
                  window.location.href = '/auth/login';
                  return of();
                }),
              );
            }
            auth.logout();
            window.location.href = '/auth/login';
            return of();
          }),
        );
      }
      return throwError(() => error);
    }),
  );
};
