import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterLink, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { CustomerService, CustomerDto } from '../../../core/services/customer.service';
import { DeliveryService } from '../../../core/services/delivery.service';
import { NotificationService } from '../../../core/services/notification.service';

@Component({
  selector: 'app-delivery-form',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule, MatSelectModule],
  templateUrl: './delivery-form.component.html',
})
export class DeliveryFormComponent implements OnInit {
  form = { customerId: '', scheduledPickupDate: '', scheduledDeliveryDate: '', priority: 0 };
  customers: CustomerDto[] = [];

  constructor(
    private router: Router,
    private customerService: CustomerService,
    private deliveryService: DeliveryService,
    private notifications: NotificationService
  ) {}

  ngOnInit(): void {
    this.customerService.getCustomers().subscribe({ next: res => (this.customers = res.items), error: () => {} });
  }

  save(): void {
    this.deliveryService.createDelivery(this.form).subscribe({
      next: () => { this.notifications.show('Delivery created.', 'success'); this.router.navigate(['/dispatch/deliveries']); },
      error: () => this.notifications.show('Create delivery failed.', 'error')
    });
  }
}
