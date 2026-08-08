import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { FormsModule } from '@angular/forms';
import { WarehouseService, WarehouseDto } from '../../core/services/warehouse.service';

@Component({
  selector: 'app-warehouse-list',
  imports: [CommonModule, RouterLink, MatButtonModule, MatCardModule, MatTableModule, MatFormFieldModule, MatInputModule, FormsModule],
  templateUrl: './warehouse-list.component.html',
})
export class WarehouseListComponent {
  displayedColumns = ['name','code','city','stateProvince','dockCount','isActive'];
  warehouses = signal<WarehouseDto[]>([]);
  loading = signal(true);
  search = '';

  constructor(private warehouseService: WarehouseService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading.set(true);
    this.warehouseService.getWarehouses(1, 20, this.search || undefined).subscribe({
      next: data => { this.warehouses.set(data.items); this.loading.set(false); },
      error: () => { this.loading.set(false); }
    });
  }
}
