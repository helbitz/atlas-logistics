
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterLink, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';

@Component({
  selector: 'app-delivery-form',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule, MatSelectModule],
  templateUrl: './delivery-form.component.html',
})
export class DeliveryFormComponent {
  form = { customerId:'', scheduledPickupDate:'', scheduledDeliveryDate:'', priority:0 };

  constructor(private router: Router) {}
  save(): void { this.router.navigate(['/dispatch/deliveries']); }
}
