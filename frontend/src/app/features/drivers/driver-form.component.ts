import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { DriverService } from '../../core/services/driver.service';
import { NotificationService } from '../../core/services/notification.service';

@Component({
  selector: 'app-driver-form',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule],
  templateUrl: './driver-form.component.html',
})
export class DriverFormComponent implements OnInit {
  private readonly driverService = inject(DriverService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);
  private readonly notifications = inject(NotificationService);

  /** Present when editing: /drivers/:id/edit. Create keeps it null. */
  private driverId: number | null = null;

  readonly isEdit = signal(false);
  readonly loading = signal(false);
  readonly saving = signal(false);

  /** Mirrors CreateDriverCommand — the backend generates employeeNumber and starts drivers Available. */
  form = { firstName:'', lastName:'', email:'', phone:'', licenseNumber:'', licenseClass:'CDL-A', licenseIssuedDate:'', licenseExpiryDate:'', dateOfBirth:'' };

  /** License expiry must be in the future (backend validator) — steer the native date picker. */
  readonly minExpiryDate = new Date(Date.now() + 86_400_000).toISOString().slice(0, 10);

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    if (!id) return;

    this.driverId = id;
    this.isEdit.set(true);
    this.loading.set(true);
    this.driverService.getDriver(id).subscribe({
      next: d => {
        this.form = {
          firstName: d.firstName ?? '',
          lastName: d.lastName ?? '',
          email: d.email ?? '',
          phone: d.phone ?? '',
          licenseNumber: d.licenseNumber ?? '',
          licenseClass: d.licenseClass ?? '',
          // The API returns full timestamps; <input type="date"> needs yyyy-MM-dd.
          licenseIssuedDate: this.toDateInput(d.licenseIssuedDate),
          licenseExpiryDate: this.toDateInput(d.licenseExpiryDate),
          dateOfBirth: this.toDateInput(d.dateOfBirth),
        };
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
        this.notifications.show('Could not load this driver.', 'error');
        void this.router.navigate(['/drivers']);
      },
    });
  }

  save(): void {
    if (this.driverId === null) {
      this.saving.set(true);
      this.driverService.createDriver(this.form).subscribe({
        next: () => { this.notifications.show('Driver created.', 'success'); this.router.navigate(['/drivers']); },
        error: () => { this.saving.set(false); this.notifications.show('Create driver failed.', 'error'); }
      });
      return;
    }

    const id = this.driverId;
    this.saving.set(true);
    this.driverService.updateDriver(id, this.form).subscribe({
      next: () => { this.notifications.show('Driver updated.', 'success'); this.router.navigate(['/drivers']); },
      error: () => { this.saving.set(false); this.notifications.show('Update driver failed.', 'error'); }
    });
  }

  /** The API returns full timestamps; the date input wants yyyy-MM-dd. */
  private toDateInput(value?: string): string {
    if (!value) return '';
    const parsed = new Date(value);
    return Number.isNaN(parsed.getTime()) ? '' : parsed.toISOString().slice(0, 10);
  }
}
