import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { MaintenanceService, Inspection } from './maintenance.service';

/**
 * This page used to render "No inspections recorded yet" unconditionally — the API had the
 * data but no endpoint. GET /api/maintenance/inspections now exists, so the list is real:
 * empty means empty, and a failed request says so instead of looking like an empty list.
 */
@Component({
  selector: 'app-inspection-list',
  imports: [
    CommonModule,
    MatButtonModule,
    MatCardModule,
    MatChipsModule,
    MatProgressSpinnerModule,
    MatTableModule,
  ],
  templateUrl: './inspection-list.component.html',
})
export class InspectionListComponent implements OnInit {
  private readonly maintenance = inject(MaintenanceService);

  protected readonly inspections = signal<Inspection[]>([]);
  protected readonly totalCount = signal(0);
  protected readonly loading = signal(true);
  protected readonly failed = signal(false);
  protected readonly displayedColumns = ['number', 'vehicle', 'type', 'date', 'result'];

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    this.loading.set(true);
    this.failed.set(false);
    this.maintenance.getInspections().subscribe({
      next: page => {
        this.inspections.set(page.items);
        this.totalCount.set(page.totalCount);
        this.loading.set(false);
      },
      error: () => {
        this.failed.set(true);
        this.loading.set(false);
      },
    });
  }

  protected date(value: string): string {
    const parsed = new Date(value);
    return Number.isNaN(parsed.getTime()) ? value : parsed.toLocaleString();
  }
}
