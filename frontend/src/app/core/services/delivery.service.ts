
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import type { Delivery, PagedResult } from '../models';

@Injectable({ providedIn: 'root' })
export class DeliveryService {
  private http = inject(HttpClient);

  getDeliveries(page = 1, pageSize = 20, status?: string): Observable<PagedResult<Delivery>> {
    let params = new HttpParams().set('pageNumber', String(page)).set('pageSize', String(pageSize));
    if (status) params = params.set('statusFilter', status);
    return this.http.get<{ success: boolean; data: PagedResult<Delivery> }>('/api/deliveries', { params }).pipe(
      map(res => res.data)
    );
  }

  getDelivery(id: number): Observable<Delivery> {
    return this.http.get<{ success: boolean; data: Delivery }>(`/api/deliveries/${id}`).pipe(
      map(res => res.data)
    );
  }

  createDelivery(delivery: any): Observable<{ deliveryId: number }> {
    return this.http.post<{ success: boolean; data: { deliveryId: number } }>('/api/deliveries', delivery).pipe(
      map(res => res.data)
    );
  }

  trackDelivery(trackingNumber: string): Observable<Delivery> {
    return this.http.get<{ success: boolean; data: Delivery }>(`/api/deliveries/tracking/${trackingNumber}`).pipe(
      map(res => res.data)
    );
  }

  updateDeliveryStatus(id: number, newStatus: string): Observable<any> {
    return this.http.patch<{ success: boolean }>(`/api/deliveries/${id}/status`, { newStatus });
  }
}
