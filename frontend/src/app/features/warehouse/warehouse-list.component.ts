
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { WarehouseService, WarehouseDto } from '../../core/services/warehouse.service';

@Component({
  selector: 'app-warehouse-list',
  imports: [CommonModule, RouterLink, MatButtonModule, MatCardModule, MatTableModule],
  templateUrl: './warehouse-list.component.html',
})
export class WarehouseListComponent implements OnInit {
  displayedColumns = ['name','code','city','stateProvince','dockCount','isActive'];
  
  warehouses: WarehouseDto[] = [];
  loading = true;

  constructor(private warehouseService: WarehouseService) {}

  ngOnInit(): void {
    this.warehouseService.getWarehouses().subscribe({
      next: (data) => {
        this.warehouses = data.items;
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }
}
