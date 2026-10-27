import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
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
export class DriverFormComponent {
  /** Mirrors CreateDriverCommand — the backend generates employeeNumber and always starts drivers Available. */
  form = { firstName:'', lastName:'', email:'', phone:'', licenseNumber:'', licenseClass:'CDL-A', licenseIssuedDate:'', licenseExpiryDate:'', dateOfBirth:'' };

  /** License expiry must be in the future (backend validator) — steer the native date picker. */
  readonly minExpiryDate = new Date(Date.now() + 86_400_000).toISOString().slice(0, 10);

  constructor(private driverService: DriverService, private router: Router, private notifications: NotificationService) {}

  save(): void {
    this.driverService.createDriver(this.form).subscribe({
      next: () => { this.notifications.show('Driver created.', 'success'); this.router.navigate(['/drivers']); },
      error: () => this.notifications.show('Create driver failed.', 'error')
    });
  }
}
