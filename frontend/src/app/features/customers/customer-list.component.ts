import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { FormsModule } from '@angular/forms';
import { CustomerService, CustomerDto } from '../../core/services/customer.service';
import { NotificationService } from '../../core/services/notification.service';

@Component({
  selector: 'app-customer-list',
  imports: [CommonModule, FormsModule, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatFormFieldModule, MatInputModule, MatDialogModule],
  templateUrl: './customer-list.component.html',
})
export class CustomerListComponent implements OnInit {
  customers = signal<CustomerDto[]>([]);
  loading = signal(true);
  search = '';

  constructor(private customerService: CustomerService, private notifications: NotificationService) {}

  ngOnInit(): void { this.load(); }

  load(): void {
    this.loading.set(true);
    this.customerService.getCustomers(1, 20, this.search || undefined).subscribe({
      next: data => { this.customers.set(data.items); this.loading.set(false); },
      error: () => { this.loading.set(false); }
    });
  }

  openCreate(): void {
    const name = prompt('Company name:');
    if (!name) return;
    this.customerService.createCustomer({ companyName: name, email: '', phone: '', isActive: true, creditLimit: 0 }).subscribe({
      next: () => { this.notifications.show('Customer created.', 'success'); this.load(); },
      error: () => this.notifications.show('Create customer failed.', 'error')
    });
  }
}
