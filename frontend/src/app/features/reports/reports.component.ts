
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-reports',
  imports: [CommonModule, MatButtonModule, MatCardModule],
  templateUrl: './reports.component.html',
})
export class ReportsComponent {
  reports = [
    { title: 'Fleet Utilization Report', icon: '📊', description: 'Analyze vehicle utilization rates and identify underused assets.' },
    { title: 'Delivery Performance', icon: '🚚', description: 'Track on-time delivery rates, average transit times, and bottlenecks.' },
    { title: 'Maintenance Costs', icon: '🔧', description: 'Breakdown of maintenance expenses by vehicle type and service category.' },
    { title: 'Driver Performance', icon: '👤', description: 'Safety scores, delivery completion rates, and violation tracking.' },
    { title: 'Fuel Consumption', icon: '⛽', description: 'Monitor fuel usage patterns and identify optimization opportunities.' },
    { title: 'Warehouse Operations', icon: '🏭', description: 'Inventory turnover, dock utilization, and throughput metrics.' },
  ];
}
