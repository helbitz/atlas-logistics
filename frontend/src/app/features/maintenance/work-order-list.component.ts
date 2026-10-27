import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MaintenanceService } from './maintenance.service';
import { NotificationService } from '../../core/services/notification.service';
import type { WorkOrder } from '../../core/models';

@Component({
  selector: 'app-work-order-list',
  imports: [CommonModule, FormsModule, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatChipsModule, MatFormFieldModule, MatInputModule, MatSelectModule],
  templateUrl: './work-order-list.component.html',
})
export class WorkOrderListComponent {
  displayedColumns = ['number','vehicleId','type','status','priority','estimatedCost'];
  items = signal<WorkOrder[]>([]);
  loading = signal(true);

  /** Inline create form shown above the table (no dialog infrastructure in this app). */
  showCreate = false;
  form = { vehicleId: 0, maintenanceType: '', description: '', priority: 0, scheduledDate: '', estimatedCost: 0 };

  constructor(private maintenanceService: MaintenanceService, private notifications: NotificationService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading.set(true);
    this.maintenanceService.getWorkOrders().subscribe({
      next: res => { this.items.set((res?.items) ?? []); this.loading.set(false); },
      error: () => { this.notifications.show('Load work orders failed.', 'error'); this.loading.set(false); }
    });
  }

  getStatusColor(status: string): string {
    const colors: Record<string,string> = {'Scheduled':'#f59e0b','InProgress':'#3b82f6','Completed':'#22c55e','Cancelled':'#6b7280','Overdue':'#ef4444'};
    return colors[status] || '#6b7280';
  }

  save(): void {
    this.maintenanceService.createWorkOrder(this.form).subscribe({
      next: () => {
        this.notifications.show('Work order created.', 'success');
        this.showCreate = false;
        this.form = { vehicleId: 0, maintenanceType: '', description: '', priority: 0, scheduledDate: '', estimatedCost: 0 };
        this.load();
      },
      error: () => this.notifications.show('Create work order failed.', 'error')
    });
  }
}
