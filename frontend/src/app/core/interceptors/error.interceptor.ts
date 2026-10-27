import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, from, switchMap, throwError } from 'rxjs';
import { AuthService } from '../services/auth.service';

/**
 * Handles expired access tokens.
 *
 * AuthService.refresh() is single-flight, so a burst of parallel 401s performs ONE
 * refresh and every request retries with the new token (the backend rotates the refresh
 * token per use — parallel refreshes used to invalidate each other and log the user out).
 * Sign-out navigates through the Router and always errors the source observable:
 * returning a never-ending empty observable left firstValueFrom() hanging.
 */
export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const auth = inject(AuthService);
  const router = inject(Router);

  const endSession = (): void => {
    auth.clearSession();
    void router.navigate(['/auth/login']);
  };

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      // Never try to refresh using the endpoint that issues tokens.
      if (error.status !== 401 || req.url.includes('/api/auth/')) {
        return throwError(() => error);
      }

      if (!auth.hasRefreshToken()) {
        endSession();
        return throwError(() => error);
      }

      return from(auth.refresh()).pipe(
        switchMap(refreshed => {
          const token = auth.token();
          if (!refreshed || !token) {
            endSession();
            return throwError(() => error);
          }

          return next(req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })).pipe(
            catchError(retryError => {
              endSession();
              return throwError(() => retryError);
            }),
          );
        }),
      );
    }),
  );
};
