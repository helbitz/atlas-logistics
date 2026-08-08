import { Component, inject, signal, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { WarehouseService } from '../../core/services/warehouse.service';

interface InventoryItem {
  id: number;
  sku: string;
  name: string;
  quantityOnHand: number;
  weightKg: number;
  category?: string;
  unitOfMeasure?: string;
  reorderLevel?: number;
}

interface WarehouseInfo {
  id: number;
  name: string;
  code: string;
  city: string;
  stateProvince: string;
}

@Component({
  selector: 'app-inventory-list',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, RouterLink],
  templateUrl: './inventory-list.component.html',
  standalone: true,
})
export class InventoryListComponent {
  warehouse = signal<WarehouseInfo | null>(null);
  items = signal<InventoryItem[]>([]);
  loading = signal(true);

  private warehouseService = inject(WarehouseService);
  private route = inject(ActivatedRoute);
  private cdr = inject(ChangeDetectorRef);

  constructor() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (id) this.load(id);
  }

  load(warehouseId: number): void {
    this.loading.set(true);
    this.warehouseService.getWarehouseInventory(warehouseId).subscribe({
      next: (data) => {
        this.warehouse.set(data.warehouse);
        this.items.set(data.items ?? []);
        this.loading.set(false);
        this.cdr.detectChanges();
      },
      error: () => {
        this.loading.set(false);
        this.cdr.detectChanges();
      },
    });
  }
}
