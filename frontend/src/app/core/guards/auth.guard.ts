
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated()) return true;

  // Dev fallback: if a token is stored but the signal hasn't initialized yet,
  // consider the user authenticated so protected pages render without manual login.
  const devToken = typeof localStorage !== 'undefined' ? localStorage.getItem('atlas_token') : null;
  if (devToken) {
    return true;
  }

  return router.createUrlTree(['/auth/login']);
};
