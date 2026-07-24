
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterLink, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';

@Component({
  selector: 'app-driver-form',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule],
  templateUrl: './driver-form.component.html',
})
export class DriverFormComponent {
  form = { employeeNumber:'', firstName:'', lastName:'', licenseNumber:'', licenseClass:'CDL-A' };

  constructor(private router: Router) {}
  save(): void { this.router.navigate(['/drivers']); }
}
