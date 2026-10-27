import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { FormsModule } from '@angular/forms';
import { WarehouseService, WarehouseDto } from '../../core/services/warehouse.service';
import { NotificationService } from '../../core/services/notification.service';

@Component({
  selector: 'app-warehouse-list',
  imports: [CommonModule, RouterLink, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatFormFieldModule, MatInputModule, FormsModule],
  templateUrl: './warehouse-list.component.html',
})
export class WarehouseListComponent {
  displayedColumns = ['name','code','city','stateProvince','dockCount','isActive'];
  warehouses = signal<WarehouseDto[]>([]);
  loading = signal(true);
  search = '';

  /** Inline create form shown above the table (no dialog infrastructure in this app). */
  showCreate = false;
  form = { name:'', code:'', streetAddress:'', city:'', stateProvince:'', postalCode:'', latitude:0, longitude:0, totalSquareMeters:0, dockCount:1 };

  constructor(private warehouseService: WarehouseService, private notifications: NotificationService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading.set(true);
    this.warehouseService.getWarehouses(1, 20, this.search || undefined).subscribe({
      next: data => { this.warehouses.set(data.items); this.loading.set(false); },
      error: () => { this.loading.set(false); }
    });
  }

  save(): void {
    this.warehouseService.createWarehouse(this.form).subscribe({
      next: () => {
        this.notifications.show('Warehouse created.', 'success');
        this.showCreate = false;
        this.form = { name:'', code:'', streetAddress:'', city:'', stateProvince:'', postalCode:'', latitude:0, longitude:0, totalSquareMeters:0, dockCount:1 };
        this.load();
      },
      error: () => this.notifications.show('Create warehouse failed.', 'error')
    });
  }
}
