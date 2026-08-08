
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export interface WarehouseDto {
  id: number;
  name: string;
  code: string;
  city: string;
  stateProvince: string;
  isActive: boolean;
  totalSquareMeters: number;
  dockCount: number;
}

export interface WarehouseListDto {
  items: WarehouseDto[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

@Injectable({ providedIn: 'root' })
export class WarehouseService {
  private http = inject(HttpClient);

  getWarehouses(page = 1, pageSize = 20, searchTerm?: string): Observable<WarehouseListDto> {
    let params = new HttpParams().set('pageNumber', String(page)).set('pageSize', String(pageSize));
    if (searchTerm) params = params.set('searchTerm', searchTerm);
    return this.http.get<{ success: boolean; data: WarehouseListDto }>('/api/warehouses', { params }).pipe(
      map(res => res.data)
    );
  }

  getWarehouse(id: number): Observable<WarehouseDto> {
    return this.http.get<{ success: boolean; data: WarehouseDto }>(`/api/warehouses/${id}`).pipe(
      map(res => res.data)
    );
  }

  getWarehouseInventory(warehouseId: number): Observable<{ warehouse: any; items: any[] }> {
    return this.http.get<{ success: boolean; data: { warehouse: any; items: any[] } }>(`/api/warehouses/${warehouseId}/inventory`).pipe(
      map(res => res.data)
    );
  }

  createWarehouse(warehouse: Partial<WarehouseDto>): Observable<{ warehouseId: number }> {
    return this.http.post<{ success: boolean; data: { warehouseId: number } }>('/api/warehouses', warehouse).pipe(
      map(res => res.data)
    );
  }
}
