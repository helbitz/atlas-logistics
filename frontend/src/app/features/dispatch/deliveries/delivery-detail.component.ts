import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatSelectModule } from '@angular/material/select';
import { MatChipsModule } from '@angular/material/chips';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { FormsModule } from '@angular/forms';
import { DeliveryService, DeliveryStopInput } from '../../../core/services/delivery.service';
import { AuthService } from '../../../core/services/auth.service';
import { NotificationService } from '../../../core/services/notification.service';
import type { Delivery, DeliveryStop } from '../../../core/models';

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

const emptyStopForm = () => ({
  addressLine1: '', addressLine2: '', city: '', stateProvince: '', postalCode: '', country: 'US',
  contactName: '', contactPhone: '', latitude: '', longitude: '', packagesTotal: '1',
});

@Component({
  selector: 'app-delivery-detail',
  imports: [
    CommonModule, RouterLink, MatButtonModule, MatCardModule, MatIconModule, MatSelectModule,
    MatChipsModule, MatFormFieldModule, MatInputModule, FormsModule,
  ],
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

  /** Mirrors the server-side [Authorize(Roles=…)] on the stop endpoints. */
  readonly canManageStops = inject(AuthService).hasRole('Dispatcher', 'FleetManager', 'OrganizationOwner', 'PlatformOwner');

  readonly showStopForm = signal(false);
  readonly savingStop = signal(false);
  readonly stopForm = signal(emptyStopForm());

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

  patchStopForm(patch: Partial<ReturnType<typeof emptyStopForm>>): void {
    this.stopForm.update(form => ({ ...form, ...patch }));
  }

  addStop(): void {
    const delivery = this.delivery();
    if (!delivery) return;

    const form = this.stopForm();
    const stop: DeliveryStopInput = {
      addressLine1: form.addressLine1.trim(),
      addressLine2: form.addressLine2.trim() || undefined,
      city: form.city.trim(),
      stateProvince: form.stateProvince.trim(),
      postalCode: form.postalCode.trim(),
      country: form.country.trim() || undefined,
      contactName: form.contactName.trim() || undefined,
      contactPhone: form.contactPhone.trim() || undefined,
      latitude: Number(form.latitude),
      longitude: Number(form.longitude),
      packagesTotal: Number(form.packagesTotal) || 1,
      // Omitted on purpose: the server continues the numbering (max + 1).
    };

    this.savingStop.set(true);
    this.service.createStop(delivery.id, stop).subscribe({
      next: () => {
        this.savingStop.set(false);
        this.showStopForm.set(false);
        this.stopForm.set(emptyStopForm());
        this.notifications.show('Stop added.', 'success');
        this.load(delivery.id);
      },
      error: (err) => {
        this.savingStop.set(false);
        this.notifications.show(this.apiMessage(err, 'Could not add this stop.'), 'error');
      }
    });
  }

  removeStop(stop: DeliveryStop): void {
    const delivery = this.delivery();
    if (!delivery) return;

    const label = stop.addressLine1 ? `stop ${stop.stopSequence} (${stop.addressLine1})` : `stop ${stop.stopSequence}`;
    if (!confirm(`Remove ${label}?`)) return;

    this.service.deleteStop(delivery.id, stop.id).subscribe({
      next: () => {
        this.notifications.show('Stop removed.', 'success');
        this.load(delivery.id);
      },
      error: (err) => this.notifications.show(this.apiMessage(err, 'Could not remove this stop.'), 'error'),
    });
  }

  /** The API answers { error: { code, message } }; prefer its wording over a generic one. */
  private apiMessage(err: unknown, fallback: string): string {
    const message = (err as { error?: { error?: { message?: string } } } | null)?.error?.error?.message;
    return message || fallback;
  }
}
