import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import type { WorkOrder } from '../../core/models';

/** Mirrors the backend CreateWorkOrderCommand — scheduledDate is an ISO date string. */
export interface CreateWorkOrderRequest {
  vehicleId: number;
  maintenanceType: string;
  description: string;
  priority: number;
  scheduledDate: string;
  estimatedCost: number;
}

export interface WorkOrderListDto { items: WorkOrder[]; totalCount: number; pageNumber: number; pageSize: number; }

@Injectable({ providedIn: 'root' })
export class MaintenanceService {
  private http = inject(HttpClient);

  getWorkOrders(): Observable<WorkOrderListDto> {
    return this.http.get<{ data: WorkOrderListDto }>('/api/maintenance').pipe(map((r) => r.data));
  }

  createWorkOrder(order: CreateWorkOrderRequest): Observable<{ workOrderId: number }> {
    // Create endpoints return the new id at the TOP level: { success: true, workOrderId: n }.
    return this.http.post<{ success: boolean; workOrderId: number }>('/api/maintenance', order).pipe(
      map(res => ({ workOrderId: res.workOrderId }))
    );
  }
}
