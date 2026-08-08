import { Injectable, inject, signal, computed, effect } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { firstValueFrom, of } from 'rxjs';
import { catchError } from 'rxjs';
import type { User, AuthResponse } from '../models';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  private _user = signal<User | null>(null);
  private _token = signal<string | null>(null);
  private _refreshToken = signal<string | null>(null);
  private _loading = signal(false);

  readonly user = this._user.asReadonly();
  readonly token = this._token.asReadonly();
  readonly isAuthenticated = computed(() => !!this._token());
  readonly loading = this._loading.asReadonly();

  constructor() {
    const storedToken = localStorage.getItem('atlas_token');
    const storedUser = localStorage.getItem('atlas_user');
    const storedRefresh = localStorage.getItem('atlas_refresh_token');
    if (storedToken && storedUser) {
      this._token.set(storedToken);
      this._user.set(JSON.parse(storedUser));
      if (storedRefresh) this._refreshToken.set(storedRefresh);
    }

    effect(() => {
      const t = this._token();
      if (t) localStorage.setItem('atlas_token', t);
      else localStorage.removeItem('atlas_token');
    });

    effect(() => {
      const u = this._user();
      if (u) localStorage.setItem('atlas_user', JSON.stringify(u));
      else localStorage.removeItem('atlas_user');
    });

    effect(() => {
      const r = this._refreshToken();
      if (r) localStorage.setItem('atlas_refresh_token', r);
      else localStorage.removeItem('atlas_refresh_token');
    });
  }

  async login(email: string, password: string): Promise<boolean> {
    this._loading.set(true);
    try {
      const response = await firstValueFrom(
        this.http.post<{ success: boolean; data: AuthResponse }>('/api/auth/login', { email, password })
      );
      if (response.success) {
        const data = response.data;
        localStorage.setItem('atlas_token', data.token);
        this._token.set(data.token);
        if (data.refreshToken) this._refreshToken.set(data.refreshToken);
        const user: User = {
          id: data.userId,
          firstName: '',
          lastName: '',
          fullName: data.userName,
          email,
          roles: data.role.split(',').map(s => s.trim()).filter(Boolean),
          phoneNumber: '',
          profilePictureUrl: undefined,
          organizationId: 0,
        };
        localStorage.setItem('atlas_user', JSON.stringify(user));
        this._user.set(user);
        await this.router.navigate(['/dashboard']);
        return true;
      }
    } catch (err) {
      console.error('Login failed:', err);
    } finally {
      this._loading.set(false);
    }
    return false;
  }

  async register(firstName: string, lastName: string, email: string, password: string): Promise<boolean> {
    this._loading.set(true);
    try {
      await firstValueFrom(
        this.http.post('/api/auth/register', { firstName, lastName, email, password })
      );
      await this.router.navigate(['/auth/login']);
      return true;
    } catch (err) {
      console.error('Registration failed:', err);
      return false;
    } finally {
      this._loading.set(false);
    }
  }

  logout(): void {
    this._token.set(null);
    this._refreshToken.set(null);
    this._user.set(null);
    localStorage.removeItem('atlas_token');
    localStorage.removeItem('atlas_user');
    localStorage.removeItem('atlas_refresh_token');
    this.router.navigate(['/auth/login']);
  }

  async refresh(): Promise<boolean> {
    const refreshToken = this._refreshToken();
    if (!refreshToken) return false;
    try {
      const response = await firstValueFrom(
        this.http.post<{ success: boolean; data: AuthResponse }>('/api/auth/refresh', { refreshToken })
      );
      if (response.success) {
        const data = response.data;
        localStorage.setItem('atlas_token', data.token);
        this._token.set(data.token);
        if (data.refreshToken) this._refreshToken.set(data.refreshToken);
        return true;
      }
    } catch {
      // fall through to false
    }
    return false;
  }

  hasRole(...roles: string[]): boolean {
    const user = this._user();
    if (!user) return false;
    return roles.some(r => user.roles.includes(r));
  }
}
