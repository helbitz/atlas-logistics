
import { Component, OnInit } from '@angular/core';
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
export class DriverListComponent implements OnInit {
  displayedColumns = ['employeeNumber','status','licenseClass','safetyScore','deliveries','actions'];
  
  drivers: DriverDto[] = [];
  loading = true;

  constructor(private driverService: DriverService) {}

  ngOnInit(): void {
    this.driverService.getDrivers().subscribe({
      next: (data) => {
        this.drivers = data.items;
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }

  getStatusColor(status: string): string {
    const colors: Record<string,string> = {'Available':'#22c55e','On Duty':'#3b82f6','Off Duty':'#9ca3af','On Break':'#f59e0b'};
    return colors[status] || '#6b7280';
  }
}
