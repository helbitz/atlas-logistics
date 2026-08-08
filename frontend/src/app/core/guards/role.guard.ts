
import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export class RoleGuard {
  static canActivate(allowedRoles: string[]): boolean {
    const user = (window as any)?.__atlas_user || JSON.parse(localStorage.getItem('atlas_user') || 'null');
    if (!user) return false;
    return allowedRoles.some((r: string) => (user.roles || []).includes(r));
  }
}

export const roleGuard = (allowedRoles: string[]): CanActivateFn => {
  return () => {
    const authService = inject(AuthService);
    const router = inject(Router);

    if (authService.hasRole(...allowedRoles)) return true;
    return router.createUrlTree(['/unauthorized']);
  };
};

export const roleDataGuard: CanActivateFn = (route, _state) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const allowedRoles = (route.data?.['roles'] as string[]) ?? [];

  if (authService.hasRole(...allowedRoles)) return true;
  return router.createUrlTree(['/unauthorized']);
};
