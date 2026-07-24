
import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { DashboardService } from '../../core/services/dashboard.service';
import type { DashboardStats } from '../../core/models';

@Component({
  selector: 'app-dashboard',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatIconModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss',
})
export class DashboardComponent implements OnInit {
  stats = signal<DashboardStats>({
    totalVehicles: 0, activeVehicles: 0, totalDrivers: 0, availableDrivers: 0,
    pendingDeliveries: 0, inTransitDeliveries: 0, completedDeliveriesToday: 0,
    overdueMaintenance: 0, averageDeliveryTimeHours: 0, onTimeDeliveryRate: 0,
  });

  constructor(private dashboardService: DashboardService) {}

  ngOnInit() {
    this.dashboardService.getStats().subscribe(s => this.stats.set(s));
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
  ];
}
