
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  // AuthService hydrates its state from localStorage in its constructor, so
  // isAuthenticated() is authoritative — no token-only fallback (expired tokens
  // would otherwise render protected pages that then 401 on every request).
  if (authService.isAuthenticated()) return true;

  return router.createUrlTree(['/auth/login']);
};
