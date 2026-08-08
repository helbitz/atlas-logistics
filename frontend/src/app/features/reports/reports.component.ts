import { Component, OnInit, inject, signal, effect, afterNextRender } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { DashboardService } from '../../core/services/dashboard.service';
import { ChartService } from '../../core/services/chart.service';
import { Router } from '@angular/router';

@Component({
  selector: 'app-reports',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatIconModule],
  templateUrl: './reports.component.html',
  styleUrls: ['./reports.component.scss'],
})
export class ReportsComponent implements OnInit {
  reports = [
    { title: 'Fleet Utilization Report', icon: '📊', description: 'Analyze vehicle utilization rates and identify underused assets.' },
    { title: 'Delivery Performance', icon: '🚚', description: 'Track on-time delivery rates, average transit times, and bottlenecks.' },
    { title: 'Maintenance Costs', icon: '🔧', description: 'Breakdown of maintenance expenses by vehicle type and service category.' },
    { title: 'Driver Performance', icon: '👤', description: 'Safety scores, delivery completion rates, and violation tracking.' },
    { title: 'Fuel Consumption', icon: '⛽', description: 'Monitor fuel usage patterns and identify optimization opportunities.' },
    { title: 'Warehouse Operations', icon: '🏭', description: 'Inventory turnover, dock utilization, and throughput metrics.' },
  ];

  trends = signal<{ labels: string[]; values: number[]; pending: number[]; inTransit: number[] } | null>(null);
  fleet = signal<{ labels: string[]; values: number[] } | null>(null);

  private dashboardService = inject(DashboardService);
  private chartService = inject(ChartService);
  private router = inject(Router);

  constructor() {
    // Redraw whenever the data signals change (canvas exists after the @if renders).
    effect(() => {
      const t = this.trends();
      const f = this.fleet();
      // Defer to a macrotask so the @if block has created the <canvas> elements.
      setTimeout(() => this.drawCharts(), 0);
    });
  }

  ngOnInit(): void {
    this.dashboardService.getTrends().subscribe({
      next: res => { this.trends.set(res); },
      error: () => {},
    });
    this.dashboardService.getFleetSummary().subscribe({
      next: res => { this.fleet.set(res); },
      error: () => {},
    });
  }

  private drawCharts(): void {
    const trendEl = document.querySelector('canvas#trendCanvas') as HTMLCanvasElement | null;
    const fleetEl = document.querySelector('canvas#fleetCanvas') as HTMLCanvasElement | null;
    const t = this.trends();
    const f = this.fleet();
    if (t?.labels.length && trendEl) {
      this.chartService.drawLine(trendEl, t.labels, t.values, '#22c55e');
    }
    if (f?.labels.length && fleetEl) {
      const palette = ['#22c55e', '#f59e0b', '#3b82f6', '#ef4444', '#8b5cf6', '#06b6d4'];
      this.chartService.drawDoughnut(fleetEl, f.labels, f.values, palette);
    }
  }
}
