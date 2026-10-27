
import { Component, OnInit, signal, viewChild, afterRenderEffect, ElementRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { DashboardService } from '../../core/services/dashboard.service';
import { DeliveryService } from '../../core/services/delivery.service';
import { ChartService } from '../../core/services/chart.service';
import { NotificationService } from '../../core/services/notification.service';
import type { DashboardStats, Delivery } from '../../core/models';

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatIconModule, MatChipsModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit {
  stats = signal<DashboardStats>({
    totalVehicles: 0, activeVehicles: 0, totalDrivers: 0, availableDrivers: 0,
    pendingDeliveries: 0, inTransitDeliveries: 0, completedDeliveriesToday: 0,
    overdueMaintenance: 0, averageDeliveryTimeHours: 0, onTimeDeliveryRate: 0,
  });

  loading = signal(true);
  trends = signal<{ labels: string[]; values: number[]; pending: number[]; inTransit: number[] }>({ labels: [], values: [], pending: [], inTransit: [] });
  fleet = signal<{ labels: string[]; values: number[] }>({ labels: [], values: [] });
  recentDeliveries = signal<Delivery[]>([]);

  // Canvases only exist once `loading` clears, so they are read lazily through view-child signals.
  private trendCanvas = viewChild<ElementRef<HTMLCanvasElement>>('trendCanvas');
  private fleetCanvas = viewChild<ElementRef<HTMLCanvasElement>>('fleetCanvas');

  private dashboardService = inject(DashboardService);
  private deliveryService = inject(DeliveryService);
  private chartService = inject(ChartService);
  private notifications = inject(NotificationService);

  constructor() {
    // Redraw whenever the canvases appear OR the chart data arrives — drawing in
    // ngAfterViewInit raced the HTTP responses and always painted empty charts.
    afterRenderEffect(() => {
      const trendCanvas = this.trendCanvas();
      const trends = this.trends();
      if (trendCanvas && trends.labels.length) {
        this.chartService.drawLine(trendCanvas.nativeElement, trends.labels, trends.values, '#22c55e');
      }

      const fleetCanvas = this.fleetCanvas();
      const fleet = this.fleet();
      if (fleetCanvas && fleet.labels.length) {
        const palette = ['#22c55e', '#f59e0b', '#3b82f6', '#ef4444', '#8b5cf6', '#06b6d4'];
        this.chartService.drawDoughnut(fleetCanvas.nativeElement, fleet.labels, fleet.values, palette);
      }
    });
  }

  ngOnInit() {
    this.dashboardService.getStats().subscribe({
      next: (s) => { this.stats.set(s); this.loading.set(false); },
      error: () => { this.notifications.show('Load dashboard stats failed.', 'error'); this.loading.set(false); },
    });

    this.dashboardService.getTrends().subscribe({
      next: (res) => this.trends.set(res),
      error: () => this.notifications.show('Load delivery trends failed.', 'error'),
    });

    this.dashboardService.getFleetSummary().subscribe({
      next: (res) => this.fleet.set(res),
      error: () => this.notifications.show('Load fleet summary failed.', 'error'),
    });

    // There is no activity endpoint — "Recent Activity" lists the latest deliveries.
    this.deliveryService.getDeliveries(1, 5).subscribe({
      next: (p) => this.recentDeliveries.set(p.items),
      error: () => this.notifications.show('Load recent deliveries failed.', 'error'),
    });
  }

  getStatusColor(status: string): string {
    const colors: Record<string,string> = {'Pending':'#f59e0b','Scheduled':'#8b5cf6','InTransit':'#3b82f6','ArrivedAtStop':'#06b6d4','Delivered':'#22c55e','Failed':'#ef4444','Cancelled':'#6b7280','Returned':'#f97316'};
    return colors[status] || '#6b7280';
  }

  kpiCards = [
    { title: 'Total Vehicles', key: 'totalVehicles' as const, icon: 'directions_car', color: '#6366f1' },
    { title: 'Active Vehicles', key: 'activeVehicles' as const, icon: 'navigation', color: '#22c55e' },
    { title: 'Total Drivers', key: 'totalDrivers' as const, icon: 'people', color: '#f59e0b' },
    { title: 'Available Drivers', key: 'availableDrivers' as const, icon: 'person_check', color: '#3b82f6' },
    { title: 'Pending Deliveries', key: 'pendingDeliveries' as const, icon: 'schedule', color: '#ef4444' },
    { title: 'In Transit', key: 'inTransitDeliveries' as const, icon: 'local_shipping', color: '#8b5cf6' },
    { title: 'Completed Today', key: 'completedDeliveriesToday' as const, icon: 'check_circle', color: '#10b981' },
    { title: 'Overdue Maintenance', key: 'overdueMaintenance' as const, icon: 'warning', color: '#f97316' },
    { title: 'Avg delivery time', key: 'averageDeliveryTimeHours' as const, icon: 'access_time', color: '#06b6d4' },
    { title: 'On-time rate', key: 'onTimeDeliveryRate' as const, icon: 'verified', color: '#84cc16' },
  ];
}
