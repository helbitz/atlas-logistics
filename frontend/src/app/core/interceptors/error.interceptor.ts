
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError, switchMap, of } from 'rxjs';
import { AuthService } from '../services/auth.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const auth = inject(AuthService);

  return next(req).pipe(
    catchError(async (error) => {
      if (error.status === 401 && !req.url.includes('/api/auth/')) {
        // Try to silently refresh the access token once.
        const refreshed = await auth.refresh();
        if (refreshed) {
          // Replay the original request with the new token.
          const newReq = req.clone({
            setHeaders: { Authorization: 'Bearer ' + auth.token()! }
          });
          return next(newReq).pipe(
            catchError((err2) => {
              auth.logout();
              router.navigate(['/auth/login']);
              return throwError(() => err2);
            })
          );
        }
        auth.logout();
        router.navigate(['/auth/login']);
      }
      return throwError(() => error);
    })
  );
};
