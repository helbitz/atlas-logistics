
import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatSelectModule } from '@angular/material/select';
import { DeliveryService } from '../../../core/services/delivery.service';
import type { Delivery } from '../../../core/models';

@Component({
  selector: 'app-delivery-list',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatChipsModule, MatSelectModule],
  templateUrl: './delivery-list.component.html',
})
export class DeliveryListComponent {
  statusFilter = '';
  deliveries = signal<Delivery[]>([]);
  displayedColumns = ['trackingNumber','status','scheduledPickupDate','priority','totalPackages'];
  loading = signal(false);

  private deliveryService = inject(DeliveryService);

  ngOnInit(): void {
    this.loadDeliveries();
  }

  loadDeliveries(): void {
    this.loading.set(true);
    this.deliveryService.getDeliveries(1, 50, this.statusFilter || undefined).subscribe({
      next: p => {
        this.deliveries.set(p.items);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }

  onStatusFilterChange(value: string): void {
    this.statusFilter = value;
    this.loadDeliveries();
  }

  trackByTracking(d: Delivery) { return d.trackingNumber ?? d.id; }

  getStatusColor(status: string): string {
    const colors: Record<string,string> = {'Pending':'#f59e0b','Scheduled':'#8b5cf6','InTransit':'#3b82f6','ArrivedAtStop':'#06b6d4','Delivered':'#22c55e','Failed':'#ef4444','Cancelled':'#6b7280','Returned':'#f97316'};
    return colors[status] || '#6b7280';
  }

  getPriorityLabel(priority: number): string {
    const labels = ['Normal','Urgent','Critical'];
    return labels[priority] ?? 'Normal';
  }
}
