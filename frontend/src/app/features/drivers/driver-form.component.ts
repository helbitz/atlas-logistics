import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { DriverService } from '../../core/services/driver.service';
import { NotificationService } from '../../core/services/notification.service';

@Component({
  selector: 'app-driver-form',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule, MatSelectModule, MatCheckboxModule],
  templateUrl: './driver-form.component.html',
})
export class DriverFormComponent {
  form = { employeeNumber:'', firstName:'', lastName:'', licenseNumber:'', licenseClass:'CDL-A', status:'Available' };

  constructor(private driverService: DriverService, private router: Router, private notifications: NotificationService) {}

  save(): void {
    this.driverService.createDriver(this.form).subscribe({
      next: () => { this.notifications.show('Driver created.', 'success'); this.router.navigate(['/drivers']); },
      error: () => this.notifications.show('Create driver failed.', 'error')
    });
  }
}
