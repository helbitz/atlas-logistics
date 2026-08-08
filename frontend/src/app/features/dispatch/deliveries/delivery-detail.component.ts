import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { FormsModule } from '@angular/forms';
import { DeliveryService } from '../../../core/services/delivery.service';
import { NotificationService } from '../../../core/services/notification.service';
import type { Delivery } from '../../../core/models';

@Component({
  selector: 'app-delivery-detail',
  imports: [CommonModule, RouterLink, MatButtonModule, MatCardModule, MatIconModule, MatSelectModule, MatChipsModule, FormsModule],
  templateUrl: './delivery-detail.component.html',
})
export class DeliveryDetailComponent implements OnInit {
  delivery = signal<Delivery | null>(null);
  status = signal('');
  loading = signal(true);
  newStop = { addressLine1: '', city: '' };

  constructor(private service: DeliveryService, private notifications: NotificationService) {}

  ngOnInit(): void {
    const id = Number(location.pathname.split('/').pop());
    if (!id) return;
    this.service.getDelivery(id).subscribe({
      next: d => {
        this.delivery.set(d);
        this.status.set(d.status);
        this.loading.set(false);
      },
      error: () => { this.loading.set(false); }
    });
  }

  saveStatus(): void {
    const current = this.delivery();
    if (!current) return;
    this.service.updateDeliveryStatus(current.id, this.status()).subscribe({
      next: () => {
        this.notifications.show('Delivery status updated.', 'success');
        this.service.getDelivery(current.id).subscribe({
          next: d => { this.delivery.set(d); this.status.set(d.status); },
          error: () => {}
        });
      },
      error: () => this.notifications.show('Failed to update delivery status.', 'error')
    });
  }

  addStop(): void {
    const current = this.delivery();
    if (!current || !this.newStop.addressLine1 || !this.newStop.city) return;
    const nextSeq = (current.stops?.length ?? 0) + 1;
    const stop = {
      id: Date.now(),
      stopSequence: nextSeq,
      addressLine1: this.newStop.addressLine1,
      city: this.newStop.city,
      stateProvince: '',
      postalCode: '',
      latitude: 0,
      longitude: 0,
      status: 'Pending'
    };
    this.delivery.update(d => d ? { ...d, stops: [...(d.stops ?? []), stop] } : d);
    this.newStop = { addressLine1: '', city: '' };
    this.notifications.show('Stop added.', 'success');
  }

  removeStop(stopId: number): void {
    const current = this.delivery();
    if (!current) return;
    const next = (current.stops ?? []).filter(s => s.id !== stopId).map((s, i) => ({ ...s, stopSequence: i + 1 }));
    this.delivery.update(d => d ? { ...d, stops: next } : d);
    this.notifications.show('Stop removed.', 'info');
  }
}
