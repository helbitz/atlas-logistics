
import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatPaginatorModule } from '@angular/material/paginator';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatChipsModule } from '@angular/material/chips';
import { VehicleService } from '../../../core/services/vehicle.service';
import type { Vehicle } from '../../../core/models';

@Component({
  selector: 'app-vehicle-list',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule,
    MatTableModule, MatPaginatorModule, MatIconModule, MatInputModule, MatFormFieldModule, MatChipsModule],
  templateUrl: './vehicle-list.component.html',
  styleUrl: './vehicle-list.component.scss',
})
export class VehicleListComponent {
  vehicles = signal<Vehicle[]>([]);
  displayedColumns = ['licensePlate','make','year','type','status','lastPosition','actions'];
  searchQuery = '';
  loading = signal(false);

  private vehicleService = inject(VehicleService);

  ngOnInit(): void {
    this.loadVehicles();
  }

  loadVehicles(): void {
    this.loading.set(true);
    this.vehicleService.getVehicles(1, 50, this.searchQuery).subscribe({
      next: r => {
        this.vehicles.set(r.items);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      }
    });
  }

  getStatusColor(status: string): string {
    const colors: Record<string,string> = { Active:'#22c55e', Inactive:'#9ca3af', UnderMaintenance:'#f59e0b', OutOfService:'#ef4444' };
    return colors[status] || '#6b7280';
  }

  deleteVehicle(id: number): void {
    if (confirm('Are you sure you want to remove this vehicle?')) {
      this.vehicleService.deleteVehicle(id).subscribe({
        next: () => {
          this.loadVehicles();
        },
        error: () => {
          this.loadVehicles();
        }
      });
    }
  }
}
