
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import type { Delivery, PagedResult } from '../models';

/** Body of POST /api/deliveries/{id}/stops — mirrors CreateDeliveryStopCommand.
 * Omit stopSequence to continue the delivery's numbering (the server picks max + 1). */
export interface DeliveryStopInput {
  addressLine1: string;
  addressLine2?: string;
  city: string;
  stateProvince: string;
  postalCode: string;
  country?: string;
  latitude: number;
  longitude: number;
  contactName?: string;
  contactPhone?: string;
  stopSequence?: number;
  packagesTotal?: number;
}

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
    // Create endpoints return the new id at the TOP level: { success: true, deliveryId: n }.
    return this.http.post<{ success: boolean; deliveryId: number }>('/api/deliveries', delivery).pipe(
      map(res => ({ deliveryId: res.deliveryId }))
    );
  }

  /** POST /api/deliveries/{id}/stops body — mirrors CreateDeliveryStopCommand. */
  createStop(deliveryId: number, stop: DeliveryStopInput): Observable<{ stopId: number }> {
    return this.http.post<{ success: boolean; stopId: number }>(`/api/deliveries/${deliveryId}/stops`, stop).pipe(
      map(res => ({ stopId: res.stopId }))
    );
  }

  deleteStop(deliveryId: number, stopId: number): Observable<boolean> {
    return this.http.delete<{ success: boolean; data: boolean }>(`/api/deliveries/${deliveryId}/stops/${stopId}`).pipe(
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
