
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

@Component({
  selector: 'app-driver-list',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatChipsModule],
  templateUrl: './driver-list.component.html',
})
export class DriverListComponent {
  // No update/delete endpoints exist on the backend, so the rows expose no action column.
  displayedColumns = ['employeeNumber','status','licenseClass','safetyScore','deliveries'];

  drivers = signal<DriverDto[]>([]);
  loading = signal(true);

  private driverService = inject(DriverService);

  ngOnInit(): void {
    this.driverService.getDrivers().subscribe({
      next: (data) => {
        this.drivers.set(data.items);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }

  getStatusColor(status: string): string {
    const colors: Record<string,string> = {'Available':'#22c55e','OnDuty':'#3b82f6','OffDuty':'#9ca3af','OnBreak':'#f59e0b','OnLeave':'#8b5cf6','Suspended':'#ef4444','Terminated':'#6b7280'};
    return colors[status] || '#6b7280';
  }
}
