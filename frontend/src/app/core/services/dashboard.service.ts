import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import type { DashboardStats } from '../models';

@Injectable({ providedIn: 'root' })
export class DashboardService {
  private http = inject(HttpClient);

  getStats(): Observable<DashboardStats> {
    return this.http.get<{ success: boolean; data: DashboardStats }>('/api/dashboard/stats')
      .pipe(map(r => r.data));
  }

  getTrends(): Observable<{ labels: string[]; values: number[]; pending: number[]; inTransit: number[] }> {
    return this.http.get<{ success: boolean; data: { labels: string[]; values: number[]; pending: number[]; inTransit: number[] } }>('/api/dashboard/delivery-trends/chart')
      .pipe(map(r => r.data));
  }

  getFleetSummary(): Observable<{ labels: string[]; values: number[] }> {
    return this.http.get<{ success: boolean; data: { labels: string[]; values: number[] } }>('/api/dashboard/fleet-summary/chart')
      .pipe(map(r => r.data));
  }
}
