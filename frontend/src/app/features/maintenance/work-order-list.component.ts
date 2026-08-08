import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MaintenanceService, WorkOrderListDto } from './maintenance.service';
import { NotificationService } from '../../core/services/notification.service';

@Component({
  selector: 'app-work-order-list',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatChipsModule],
  templateUrl: './work-order-list.component.html',
})
export class WorkOrderListComponent {
  displayedColumns = ['number','vehicleId','type','status','priority','estimatedCost'];
  items = signal<any[]>([]);
  loading = signal(true);

  constructor(private maintenanceService: MaintenanceService, private notifications: NotificationService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading.set(true);
    this.maintenanceService.getWorkOrders().subscribe({
      next: res => { this.items.set((res?.items) ?? []); this.loading.set(false); },
      error: () => { this.loading.set(false); }
    });
  }

  getStatusColor(status: string): string {
    const colors: Record<string,string> = {'Scheduled':'#f59e0b','In Progress':'#3b82f6','Completed':'#22c55e','Overdue':'#ef4444'};
    return colors[status] || '#6b7280';
  }

  createDemo(): void {
    this.maintenanceService.createWorkOrder({ vehicleId: 1, maintenanceType:'Oil Change', description:'Routine service', priority:1, scheduledDate:new Date().toISOString() }).subscribe({
      next: () => { alert('Work order created.'); this.load(); },
      error: () => alert('Create work order failed.')
    });
  }
}
