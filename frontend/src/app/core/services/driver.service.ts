
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export interface DriverDto {
  id: number;
  employeeNumber: string;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  phone?: string | null;
  status: string;
  licenseNumber: string;
  licenseClass: string;
  licenseExpiryDate: string;
  /** Only GET /api/drivers/{id} returns these two; the list omits them. */
  licenseIssuedDate?: string;
  dateOfBirth?: string;
  safetyScore: number;
  totalDeliveriesCompleted: number;
}

export interface DriverListDto {
  items: DriverDto[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

/** Mirrors the backend CreateDriverCommand — dates are ISO strings. */
export interface CreateDriverRequest {
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  licenseNumber: string;
  licenseClass: string;
  licenseIssuedDate: string;
  licenseExpiryDate: string;
  dateOfBirth: string;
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

  createDriver(driver: CreateDriverRequest): Observable<{ driverId: number }> {
    // Create endpoints return the new id at the TOP level: { success: true, driverId: n }.
    return this.http.post<{ success: boolean; driverId: number }>('/api/drivers', driver).pipe(
      map(res => ({ driverId: res.driverId }))
    );
  }

  /** Partial update — omit a field to leave it unchanged (mirrors UpdateDriverCommand). */
  updateDriver(id: number, changes: Partial<CreateDriverRequest> & { status?: string }): Observable<boolean> {
    return this.http.put<{ success: boolean; data: boolean }>(`/api/drivers/${id}`, changes).pipe(
      map(res => res.data)
    );
  }

  deleteDriver(id: number): Observable<boolean> {
    return this.http.delete<{ success: boolean; data: boolean }>(`/api/drivers/${id}`).pipe(
      map(res => res.data)
    );
  }
}
