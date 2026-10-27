import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { FormsModule } from '@angular/forms';
import { CustomerService, CustomerDto } from '../../core/services/customer.service';
import { NotificationService } from '../../core/services/notification.service';

@Component({
  selector: 'app-customer-list',
  imports: [CommonModule, FormsModule, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatFormFieldModule, MatInputModule],
  templateUrl: './customer-list.component.html',
})
export class CustomerListComponent implements OnInit {
  customers = signal<CustomerDto[]>([]);
  loading = signal(true);
  search = '';

  /** Inline create form shown above the table (no dialog infrastructure in this app). */
  showCreate = false;
  form = { companyName:'', contactPerson:'', email:'', phone:'' };

  constructor(private customerService: CustomerService, private notifications: NotificationService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading.set(true);
    this.customerService.getCustomers(1, 20, this.search || undefined).subscribe({
      next: data => { this.customers.set(data.items); this.loading.set(false); },
      error: () => { this.loading.set(false); }
    });
  }

  save(): void {
    // CreateCustomerCommand also carries address members — they are required, non-nullable strings.
    this.customerService.createCustomer({
      companyName: this.form.companyName,
      contactPerson: this.form.contactPerson,
      email: this.form.email,
      phone: this.form.phone,
      streetAddress: '',
      city: '',
      stateProvince: '',
      postalCode: '',
      country: 'US',
      creditLimit: 0,
    }).subscribe({
      next: () => {
        this.notifications.show('Customer created.', 'success');
        this.showCreate = false;
        this.form = { companyName:'', contactPerson:'', email:'', phone:'' };
        this.load();
      },
      error: () => this.notifications.show('Create customer failed.', 'error')
    });
  }
}
