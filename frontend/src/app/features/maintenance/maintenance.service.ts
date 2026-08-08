import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export interface WorkOrder { number: string; vehicleId: number; status: string; maintenanceType: string; description: string; priority: number; scheduledDate: string; estimatedCost: number; actualCost?: number; }

export interface WorkOrderListDto { items: WorkOrder[]; totalCount: number; pageNumber: number; pageSize: number; }

@Injectable({ providedIn: 'root' })
export class MaintenanceService {
  private http = inject(HttpClient);

  getWorkOrders(): Observable<WorkOrderListDto> {
    return this.http.get<{ data: WorkOrderListDto }>('/api/maintenance').pipe(map((r) => r.data));
  }

  createWorkOrder(order: Partial<WorkOrder>): Observable<{ workOrderId: number }> {
    return this.http.post<{ workOrderId: number }>('/api/maintenance', order);
  }
}
