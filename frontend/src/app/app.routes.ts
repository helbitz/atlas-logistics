
import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleDataGuard } from './core/guards/role.guard';
import { environment } from '../environments/environment';

export const routes: Routes = [
  // Demo mode auto-signs the visitor in, so the landing route opens the dashboard.
  { path: '', redirectTo: environment.demo ? '/dashboard' : '/auth/login', pathMatch: 'full' },
  
  // Auth routes (public)
  {
    path: 'auth',
    children: [
      { path: 'login', loadComponent: () => import('./features/auth/components/login/login.component').then(m => m.LoginComponent) },
      { path: 'register', loadComponent: () => import('./features/auth/components/register/register.component').then(m => m.RegisterComponent) },
    ],
  },

  // Protected routes with layout shell
  {
    path: '',
    canActivate: [authGuard],
    loadComponent: () => import('./layout/layout.component').then(m => m.LayoutComponent),
    children: [
      { path: 'dashboard', loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent) },
          
      // Fleet management
      { path: 'fleet/vehicles', loadComponent: () => import('./features/fleet/vehicles/vehicle-list.component').then(m => m.VehicleListComponent) },
      { path: 'fleet/vehicles/new', loadComponent: () => import('./features/fleet/vehicles/vehicle-form.component').then(m => m.VehicleFormComponent) },
      { path: 'fleet/vehicles/:id/edit', loadComponent: () => import('./features/fleet/vehicles/vehicle-form.component').then(m => m.VehicleFormComponent) },

      // Drivers
      { path: 'drivers', loadComponent: () => import('./features/drivers/driver-list.component').then(m => m.DriverListComponent) },
      { path: 'drivers/new', loadComponent: () => import('./features/drivers/driver-form.component').then(m => m.DriverFormComponent) },
      { path: 'drivers/:id/edit', loadComponent: () => import('./features/drivers/driver-form.component').then(m => m.DriverFormComponent) },

      // Dispatch & Deliveries
      { path: 'dispatch/deliveries', loadComponent: () => import('./features/dispatch/deliveries/delivery-list.component').then(m => m.DeliveryListComponent) },
      { path: 'dispatch/deliveries/new', loadComponent: () => import('./features/dispatch/deliveries/delivery-form.component').then(m => m.DeliveryFormComponent) },
      { path: 'dispatch/deliveries/:id', loadComponent: () => import('./features/dispatch/deliveries/delivery-detail.component').then(m => m.DeliveryDetailComponent) },

      // Live tracking map
      { path: 'tracking', loadComponent: () => import('./features/tracking/tracking-map.component').then(m => m.TrackingMapComponent) },

      // Maintenance
      { path: 'maintenance/work-orders', loadComponent: () => import('./features/maintenance/work-order-list.component').then(m => m.WorkOrderListComponent) },
      { path: 'maintenance/inspections', loadComponent: () => import('./features/maintenance/inspection-list.component').then(m => m.InspectionListComponent) },

      // Warehouse & Inventory
      { path: 'warehouse', loadComponent: () => import('./features/warehouse/warehouse-list.component').then(m => m.WarehouseListComponent) },
      { path: 'warehouse/:id/inventory', loadComponent: () => import('./features/warehouse/inventory-list.component').then(m => m.InventoryListComponent) },

      // Customers
      { path: 'customers', loadComponent: () => import('./features/customers/customer-list.component').then(m => m.CustomerListComponent) },

      // Reports & Analytics
      { path: 'reports', canActivate: [roleDataGuard], data: { roles: ['OrganizationOwner','PlatformOwner','FleetManager'] }, loadComponent: () => import('./features/reports/reports.component').then(m => m.ReportsComponent) },

      // Admin
      // Own profile — every signed-in user, not just the platform owner: the page edits the
      // caller's own account through /api/users/me.
      { path: 'admin/settings', loadComponent: () => import('./features/admin/settings.component').then(m => m.SettingsComponent) },
      { path: 'admin/users', canActivate: [roleDataGuard], data: { roles: ['PlatformOwner','OrganizationOwner'] }, loadComponent: () => import('./features/admin/user-management.component').then(m => m.UserManagementComponent) },
      { path: 'notifications', loadComponent: () => import('./features/admin/notification-center.component').then(m => m.NotificationCenterComponent) },
      { path: 'unauthorized', loadComponent: () => import('./features/admin/unauthorized.component').then(m => m.UnauthorizedComponent) },
      { path: 'audit-log', loadComponent: () => import('./features/admin/audit-log.component').then(m => m.AuditLogComponent) },

      // Fallback within layout
      { path: '**', redirectTo: '/dashboard' },
    ],
  },

  // Global fallback
  { path: '**', redirectTo: '/auth/login' },
];
