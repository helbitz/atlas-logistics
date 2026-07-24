
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MaintenanceService, WorkOrderDto } from '../../core/services/maintenance.service';

@Component({
  selector: 'app-work-order-list',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatChipsModule],
  templateUrl: './work-order-list.component.html',
})
export class WorkOrderListComponent implements OnInit {
  displayedColumns = ['number','vehicleId','type','status','priority','estimatedCost'];
  
  workOrders: WorkOrderDto[] = [];
  loading = true;

  constructor(private maintenanceService: MaintenanceService) {}

  ngOnInit(): void {
    this.maintenanceService.getWorkOrders().subscribe({
      next: (data) => {
        this.workOrders = data.items;
        this.loading = false;
      },
      error: (err) => { console.error('Failed to load work orders:', err); this.loading = false; }
    });
  }

  getStatusColor(status: string): string {
    const colors: Record<string,string> = {'Scheduled':'#f59e0b','In Progress':'#3b82f6','Completed':'#22c55e','Overdue':'#ef4444'};
    return colors[status] || '#6b7280';
  }
}
