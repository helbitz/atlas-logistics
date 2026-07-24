
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'app-delivery-list',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatChipsModule, MatSelectModule],
  templateUrl: './delivery-list.component.html',
})
export class DeliveryListComponent {
  statusFilter = '';
  
  deliveries = [
    { id:1, trackingNumber:'DLV-20250101-12345', status:'In Transit', scheduledPickupDate:new Date(), priority:1, totalPackages:12 },
    { id:2, trackingNumber:'DLV-20250101-67890', status:'Pending', scheduledPickupDate:new Date(), priority:0, totalPackages:5 },
    { id:3, trackingNumber:'DLV-20250101-11111', status:'Delivered', scheduledPickupDate:new Date(), priority:2, totalPackages:8 },
  ];

  getStatusColor(status: string): string {
    const colors: Record<string,string> = {'Pending':'#f59e0b','In Transit':'#3b82f6','Delivered':'#22c55e','Failed':'#ef4444'};
    return colors[status] || '#6b7280';
  }

  getPriorityLabel(priority: number): string {
    const labels = ['Normal','Urgent','Critical'];
    return labels[priority] || 'Normal';
  }
}
