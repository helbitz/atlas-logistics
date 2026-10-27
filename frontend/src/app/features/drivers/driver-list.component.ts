
import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { DriverService, DriverDto } from '../../core/services/driver.service';
import { AuthService } from '../../core/services/auth.service';
import { NotificationService } from '../../core/services/notification.service';

@Component({
  selector: 'app-driver-list',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatChipsModule],
  templateUrl: './driver-list.component.html',
})
export class DriverListComponent {
  displayedColumns = ['name', 'employeeNumber', 'status', 'licenseClass', 'safetyScore', 'deliveries', 'actions'];

  drivers = signal<DriverDto[]>([]);
  loading = signal(true);
  failed = signal(false);

  /** Mirrors the server-side [Authorize(Roles=…)] on PUT/DELETE /api/drivers/{id}. */
  readonly canManage = inject(AuthService).hasRole('FleetManager', 'OrganizationOwner', 'PlatformOwner');

  private readonly driverService = inject(DriverService);
  private readonly notifications = inject(NotificationService);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.failed.set(false);
    this.driverService.getDrivers().subscribe({
      next: (data) => {
        this.drivers.set(data.items);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.failed.set(true);
      }
    });
  }

  remove(driver: DriverDto): void {
    // Soft delete on the server: the row stops showing up, its history survives.
    if (!confirm(`Remove driver ${driver.fullName || driver.employeeNumber}? Past deliveries keep the record.`)) {
      return;
    }

    this.driverService.deleteDriver(driver.id).subscribe({
      next: () => {
        this.notifications.show('Driver removed.', 'success');
        this.load();
      },
      error: () => this.notifications.show('Could not remove this driver.', 'error'),
    });
  }

  getStatusColor(status: string): string {
    const colors: Record<string,string> = {'Available':'#22c55e','OnDuty':'#3b82f6','OffDuty':'#9ca3af','OnBreak':'#f59e0b','OnLeave':'#8b5cf6','Suspended':'#ef4444','Terminated':'#6b7280'};
    return colors[status] || '#6b7280';
  }
}
