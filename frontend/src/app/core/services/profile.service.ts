import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { UserProfile } from '../models';

export interface ProfileUpdate {
  firstName: string;
  lastName: string;
  phoneNumber?: string | null;
  profilePictureUrl?: string | null;
  preferredLanguage?: string | null;
  timeZone?: string | null;
}

/**
 * The caller's own profile. These routes take no id — the server derives the user from the
 * access token — so there is no parameter that could be tampered with to edit somebody else.
 */
@Injectable({ providedIn: 'root' })
export class ProfileService {
  private http = inject(HttpClient);

  me(): Observable<UserProfile> {
    return this.http.get<{ success: boolean; data: UserProfile }>('/api/users/me').pipe(map(r => r.data));
  }

  update(payload: ProfileUpdate): Observable<UserProfile> {
    return this.http.put<{ success: boolean; data: UserProfile }>('/api/users/me', payload).pipe(map(r => r.data));
  }
}
