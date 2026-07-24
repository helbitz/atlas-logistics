
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { CustomerService, CustomerDto } from '../../core/services/customer.service';

@Component({
  selector: 'app-customer-list',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatTableModule, MatIconModule],
  templateUrl: './customer-list.component.html',
})
export class CustomerListComponent implements OnInit {
  displayedColumns = ['companyName','email','phone','creditLimit','isActive'];
  
  customers: CustomerDto[] = [];
  loading = true;

  constructor(private customerService: CustomerService) {}

  ngOnInit(): void {
    this.customerService.getCustomers().subscribe({
      next: (data) => {
        this.customers = data.items;
        this.loading = false;
      },
      error: () => { this.loading = false; }
    });
  }
}
