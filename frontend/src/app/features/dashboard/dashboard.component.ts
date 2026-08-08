
import { Component, OnInit, signal, AfterViewInit, ViewChild, ElementRef, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { DashboardService } from '../../core/services/dashboard.service';
import { ChartService } from '../../core/services/chart.service';
import type { DashboardStats } from '../../core/models';

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatIconModule, MatChipsModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit, AfterViewInit {
  stats = signal<DashboardStats>({
    totalVehicles: 0, activeVehicles: 0, totalDrivers: 0, availableDrivers: 0,
    pendingDeliveries: 0, inTransitDeliveries: 0, completedDeliveriesToday: 0,
    overdueMaintenance: 0, averageDeliveryTimeHours: 0, onTimeDeliveryRate: 0,
  });

  loading = true;
  trends: { labels: string[]; values: number[]; pending: number[]; inTransit: number[] } = { labels: [], values: [], pending: [], inTransit: [] };
  fleet: { labels: string[]; values: number[] } = { labels: [], values: [] };

  @ViewChild('trendCanvas') trendCanvas!: ElementRef<HTMLCanvasElement>;
  @ViewChild('fleetCanvas') fleetCanvas!: ElementRef<HTMLCanvasElement>;

  private dashboardService = inject(DashboardService);
  private chartService = inject(ChartService);

  constructor() {}

  ngOnInit() {
    this.dashboardService.getStats().subscribe({
      next: (s) => { this.stats.set(s); this.loading = false; },
      error: () => (this.loading = false),
    });

    this.dashboardService.getTrends().subscribe({
      next: (res) => (this.trends = res),
      error: () => {},
    });

    this.dashboardService.getFleetSummary().subscribe({
      next: (res) => (this.fleet = res),
      error: () => {},
    });
  }

  ngAfterViewInit(): void {
    // Draw charts once their canvas are in the DOM
    this.drawTrendsChart();
    this.drawFleetChart();
  }

  private drawTrendsChart(): void {
    const canvas = this.trendCanvas?.nativeElement;
    if (!canvas || !this.trends.labels.length) return;
    this.chartService.drawLine(canvas, this.trends.labels, this.trends.values, '#22c55e');
  }

  private drawFleetChart(): void {
    const canvas = this.fleetCanvas?.nativeElement;
    if (!canvas || !this.fleet.labels.length) return;
    const palette = ['#22c55e', '#f59e0b', '#3b82f6', '#ef4444', '#8b5cf6', '#06b6d4'];
    this.chartService.drawDoughnut(canvas, this.fleet.labels, this.fleet.values, palette);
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
