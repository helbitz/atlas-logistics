import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { FormsModule } from '@angular/forms';
import { DeliveryService } from '../../../core/services/delivery.service';
import { NotificationService } from '../../../core/services/notification.service';
import type { Delivery } from '../../../core/models';

/** Values must match DeliveryStatus enum member names — the API binds them as enums. */
const STATUS_OPTIONS: { value: string; label: string }[] = [
  { value: 'Pending', label: 'Pending' },
  { value: 'Scheduled', label: 'Scheduled' },
  { value: 'InTransit', label: 'In Transit' },
  { value: 'ArrivedAtStop', label: 'Arrived At Stop' },
  { value: 'Delivered', label: 'Delivered' },
  { value: 'Failed', label: 'Failed' },
  { value: 'Cancelled', label: 'Cancelled' },
];

@Component({
  selector: 'app-delivery-detail',
  imports: [CommonModule, RouterLink, MatButtonModule, MatCardModule, MatIconModule, MatSelectModule, MatChipsModule, FormsModule],
  templateUrl: './delivery-detail.component.html',
})
export class DeliveryDetailComponent implements OnInit {
  private service = inject(DeliveryService);
  private notifications = inject(NotificationService);
  private route = inject(ActivatedRoute);

  delivery = signal<Delivery | null>(null);
  status = signal('');
  loading = signal(true);
  readonly statusOptions = STATUS_OPTIONS;

  ngOnInit(): void {
    // Route parameters, not location.pathname parsing — works with any route shape
    // and with component input binding enabled.
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) {
      this.loading.set(false);
      return;
    }
    this.load(id);
  }

  private load(id: number): void {
    this.service.getDelivery(id).subscribe({
      next: d => {
        this.delivery.set(d);
        this.status.set(d.status);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.notifications.show('Could not load this delivery.', 'error');
      }
    });
  }

  saveStatus(): void {
    const current = this.delivery();
    const next = this.status();
    if (!current || !next) return;

    this.service.updateDeliveryStatus(current.id, next).subscribe({
      next: () => {
        this.notifications.show('Delivery status updated.', 'success');
        this.load(current.id);
      },
      error: () => this.notifications.show('Failed to update delivery status.', 'error')
    });
  }
}
