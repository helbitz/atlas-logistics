
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export interface WorkOrderDto {
  id: number;
  workOrderNumber: string;
  vehicleId: number;
  status: string;
  maintenanceType: string;
  description: string;
  priority: number;
  scheduledDate: string;
  estimatedCost: number;
}

export interface WorkOrderListDto {
  items: WorkOrderDto[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

@Injectable({ providedIn: 'root' })
export class MaintenanceService {
  private http = inject(HttpClient);

  getWorkOrders(page = 1, pageSize = 20, searchTerm?: string): Observable<WorkOrderListDto> {
    let params = new HttpParams().set('pageNumber', String(page)).set('pageSize', String(pageSize));
    if (searchTerm) params = params.set('searchTerm', searchTerm);
    return this.http.get<{ success: boolean; data: WorkOrderListDto }>('/api/maintenance', { params }).pipe(
      map(res => res.data)
    );
  }

  createWorkOrder(order: Partial<WorkOrderDto>): Observable<{ workOrderId: number }> {
    return this.http.post<{ success: boolean; data: { workOrderId: number } }>('/api/maintenance', order).pipe(
      map(res => res.data)
    );
  }
}
