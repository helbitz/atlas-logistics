
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export interface DriverDto {
  id: number;
  employeeNumber: string;
  status: string;
  licenseNumber: string;
  licenseClass: string;
  licenseExpiryDate: string;
  safetyScore: number;
  totalDeliveriesCompleted: number;
}

export interface DriverListDto {
  items: DriverDto[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

@Injectable({ providedIn: 'root' })
export class DriverService {
  private http = inject(HttpClient);

  getDrivers(page = 1, pageSize = 20, searchTerm?: string): Observable<DriverListDto> {
    let params = new HttpParams().set('pageNumber', String(page)).set('pageSize', String(pageSize));
    if (searchTerm) params = params.set('searchTerm', searchTerm);
    return this.http.get<{ success: boolean; data: DriverListDto }>('/api/drivers', { params }).pipe(
      map(res => res.data)
    );
  }

  getDriver(id: number): Observable<DriverDto> {
    return this.http.get<{ success: boolean; data: DriverDto }>(`/api/drivers/${id}`).pipe(
      map(res => res.data)
    );
  }

  createDriver(driver: Partial<DriverDto>): Observable<{ driverId: number }> {
    return this.http.post<{ success: boolean; data: { driverId: number } }>('/api/drivers', driver).pipe(
      map(res => res.data)
    );
  }
}
