
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import type { Vehicle, PagedResult } from '../models';

@Injectable({ providedIn: 'root' })
export class VehicleService {
  private http = inject(HttpClient);

  getVehicles(page = 1, pageSize = 20, search?: string): Observable<PagedResult<Vehicle>> {
    let params = new HttpParams().set('pageNumber', String(page)).set('pageSize', String(pageSize));
    if (search) params = params.set('search', search);
    return this.http.get<{ success: boolean; data: PagedResult<Vehicle> }>('/api/vehicles', { params }).pipe(
      map(res => res.data)
    );
  }

  getVehicle(id: number): Observable<Vehicle> {
    return this.http.get<{ success: boolean; data: Vehicle }>(`/api/vehicles/${id}`).pipe(
      map(res => res.data)
    );
  }

  createVehicle(vehicle: Partial<Vehicle>): Observable<{ vehicleId: number }> {
    // Create endpoints return the new id at the TOP level: { success: true, vehicleId: n }.
    return this.http.post<{ success: boolean; vehicleId: number }>('/api/vehicles', vehicle).pipe(
      map(res => ({ vehicleId: res.vehicleId }))
    );
  }

  updateVehicle(id: number, vehicle: Partial<Vehicle>): Observable<any> {
    return this.http.put(`/api/vehicles/${id}`, vehicle);
  }

  deleteVehicle(id: number): Observable<void> {
    return this.http.delete<void>(`/api/vehicles/${id}`);
  }
}
