
import { Component, inject, signal } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../core/services/auth.service';
import { NotificationService } from '../core/services/notification.service';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatButtonModule } from '@angular/material/button';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatBadgeModule } from '@angular/material/badge';
import { MatInputModule } from '@angular/material/input';
import { MatMenuModule } from '@angular/material/menu';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-layout',
  imports: [
    RouterOutlet, RouterLink, RouterLinkActive, CommonModule,
    MatSidenavModule, MatListModule, MatIconModule, MatButtonModule,
    MatToolbarModule, MatBadgeModule, MatInputModule, MatMenuModule,
  ],
  templateUrl: './layout.component.html',
  styleUrl: './layout.component.scss',
})
export class LayoutComponent {
  authService = inject(AuthService);
  notifications = inject(NotificationService);
  isSidebarOpen = signal(true);

  menuItems = [
    { path: '/dashboard', label: 'Dashboard', icon: 'dashboard' },
    { separator: true },
    { group: 'Fleet Management', items: [
      { path: '/fleet/vehicles', label: 'Vehicles', icon: 'directions_car' },
      { path: '/drivers', label: 'Drivers', icon: 'people' },
    ]},
    { separator: true },
    { group: 'Operations', items: [
      { path: '/dispatch/deliveries', label: 'Deliveries', icon: 'local_shipping' },
      { path: '/tracking', label: 'Live Tracking', icon: 'my_location' },
    ]},
    { separator: true },
    { group: 'Maintenance', items: [
      { path: '/maintenance/work-orders', label: 'Work Orders', icon: 'build' },
      { path: '/maintenance/inspections', label: 'Inspections', icon: 'fact_check' },
    ]},
    { separator: true },
    { group: 'Warehouse', items: [
      { path: '/warehouse', label: 'Warehouses', icon: 'warehouse' },
    ]},
    { separator: true },
    { group: 'Business', items: [
      { path: '/customers', label: 'Customers', icon: 'business' },
      { path: '/reports', label: 'Reports', icon: 'assessment' },
    ]},
    { separator: true },
    { group: 'Administration', items: [
      { path: '/admin/settings', label: 'Settings', icon: 'settings' },
      { path: '/admin/users', label: 'Users & Roles', icon: 'admin_panel_settings' },
    ]},
  ];

  toggleSidebar(): void { this.isSidebarOpen.update(v => !v); }
  logout(): void { this.authService.logout(); }
}
