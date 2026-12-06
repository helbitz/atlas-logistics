import { Injectable, inject, signal, computed, effect } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { firstValueFrom, of } from 'rxjs';
import { catchError } from 'rxjs';
import type { User, AuthResponse, UserProfile } from '../models';
import { environment } from '../../../environments/environment';
import { DEMO_REFRESH_TOKEN, DEMO_TOKEN, DEMO_USER } from '../demo/demo-data';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);

  private _user = signal<User | null>(null);
  private _token = signal<string | null>(null);
  private _refreshToken = signal<string | null>(null);
  private _loading = signal(false);
  private refreshPromise: Promise<boolean> | null = null;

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

    // Static demo: there is no login screen or API. Seed a PlatformOwner session so the
    // visitor lands straight on the dashboard with every role-guarded route available.
    if (environment.demo && !storedToken) {
      this._token.set(DEMO_TOKEN);
      this._user.set(DEMO_USER);
      this._refreshToken.set(DEMO_REFRESH_TOKEN);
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

    // The copy in localStorage is a snapshot from the last session; re-read the account so
    // a renamed user or a changed role shows up without signing out. Failures are ignored:
    // the cached copy is good enough to render the shell.
    if (storedToken) void this.loadProfile();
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
          organizationId: data.organizationId ?? 0,
        };
        localStorage.setItem('atlas_user', JSON.stringify(user));
        this._user.set(user);
        // The login payload only carries a display name and a role string; pull the real
        // account (first/last name, email, phone) before rendering the shell.
        await this.loadProfile();
        await this.router.navigate(['/dashboard']);
        return true;
      }
    } catch (err) {
      // Surface why (invalid credentials, lockout, network) instead of a silent false.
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
    // Revoke the server-side refresh token before forgetting it; otherwise a stolen
    // token keeps working for its full 7-day lifetime after "sign out".
    const refreshToken = this._refreshToken();
    if (refreshToken) {
      this.http.post('/api/auth/logout', { refreshToken }).subscribe({ error: () => {} });
    }
    this.clearSession();
    void this.router.navigate(['/auth/login']);
  }

  /** Clears local state only — used when the session is already dead server-side. */
  clearSession(): void {
    this._token.set(null);
    this._refreshToken.set(null);
    this._user.set(null);
    localStorage.removeItem('atlas_token');
    localStorage.removeItem('atlas_user');
    localStorage.removeItem('atlas_refresh_token');
  }

  /**
   * Single-flight refresh. The backend rotates the refresh token on every success, so
   * N concurrent 401s each calling refresh() invalidates each other and logs the user out.
   * Concurrent callers share one promise and all observe its result.
   */
  refresh(): Promise<boolean> {
    this.refreshPromise ??= this.performRefresh()
      .catch(() => false)
      .finally(() => { this.refreshPromise = null; });

    return this.refreshPromise;
  }

  private async performRefresh(): Promise<boolean> {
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

  /** True when a refresh token is held — the interceptor uses this to avoid a doomed refresh. */
  hasRefreshToken(): boolean {
    return !!this._refreshToken();
  }

  /** Replace the cached account after a server-side write (profile save) so the UI agrees with the API. */
  patchUser(user: User): void {
    this._user.set(user);
  }

  /**
   * Read the signed-in account from the API. Non-fatal by design: an expired or
   * pre-existing token must not lock anybody out of the shell they could already load.
   */
  async loadProfile(): Promise<void> {
    if (!this._token()) return;
    try {
      const res = await firstValueFrom(
        this.http.get<{ success: boolean; data: UserProfile }>('/api/users/me').pipe(catchError(() => of(null))),
      );
      const profile = res?.data;
      if (!profile) return;
      this._user.set({
        id: profile.id,
        firstName: profile.firstName,
        lastName: profile.lastName,
        fullName: profile.fullName,
        email: profile.email,
        phoneNumber: profile.phoneNumber ?? undefined,
        profilePictureUrl: profile.profilePictureUrl ?? undefined,
        roles: profile.roles ?? [],
        organizationId: profile.organizationId ?? 0,
      });
    } catch {
      // keep whatever is cached
    }
  }
}
