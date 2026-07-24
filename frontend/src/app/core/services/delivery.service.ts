
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import type { Delivery, PagedResult } from '../models';

@Injectable({ providedIn: 'root' })
export class DeliveryService {
  private http = inject(HttpClient);

  getDeliveries(page = 1, pageSize = 20, status?: string): Observable<PagedResult<Delivery>> {
    let params = new HttpParams().set('pageNumber', String(page)).set('pageSize', String(pageSize));
    if (status) params = params.set('statusFilter', status);
    return this.http.get<PagedResult<Delivery>>('/api/deliveries', { params });
  }

  getDelivery(id: number): Observable<Delivery> {
    return this.http.get<Delivery>(`/api/deliveries/${id}`);
  }

  createDelivery(delivery: any): Observable<{ deliveryId: number }> {
    return this.http.post<{ deliveryId: number }>('/api/deliveries', delivery);
  }

  trackDelivery(trackingNumber: string): Observable<Delivery> {
    return this.http.get<Delivery>(`/api/deliveries/tracking/${trackingNumber}`);
  }
}
