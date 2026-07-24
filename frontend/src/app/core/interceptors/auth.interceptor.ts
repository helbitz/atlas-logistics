
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  let token = authService.token();

  // Fallback to localStorage if the signal hasn't propagated yet during route resolution
  if (!token) {
    token = localStorage.getItem('atlas_token');
  }

  if (token) {
    req = req.clone({
      setHeaders: { Authorization: 'Bearer ' + token }
    });
  }

  return next(req);
};
