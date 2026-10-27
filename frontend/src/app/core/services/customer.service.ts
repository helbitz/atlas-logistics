
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';

export interface CustomerDto {
  id: number;
  companyName: string;
  contactPerson: string;
  email: string;
  phone: string;
  isActive: boolean;
  creditLimit: number;
}

export interface CustomerListDto {
  items: CustomerDto[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
}

/** Mirrors the backend CreateCustomerCommand — its address members are required (non-nullable) strings. */
export interface CreateCustomerRequest {
  companyName: string;
  contactPerson: string;
  email: string;
  phone: string;
  streetAddress: string;
  city: string;
  stateProvince: string;
  postalCode: string;
  country: string;
  creditLimit: number;
}

@Injectable({ providedIn: 'root' })
export class CustomerService {
  private http = inject(HttpClient);

  getCustomers(page = 1, pageSize = 20, searchTerm?: string): Observable<CustomerListDto> {
    let params = new HttpParams().set('pageNumber', String(page)).set('pageSize', String(pageSize));
    if (searchTerm) params = params.set('searchTerm', searchTerm);
    return this.http.get<{ success: boolean; data: CustomerListDto }>('/api/customers', { params }).pipe(
      map(res => res.data)
    );
  }

  getCustomer(id: number): Observable<CustomerDto> {
    return this.http.get<{ success: boolean; data: CustomerDto }>(`/api/customers/${id}`).pipe(
      map(res => res.data)
    );
  }

  createCustomer(customer: CreateCustomerRequest): Observable<{ customerId: number }> {
    // Create endpoints return the new id at the TOP level: { success: true, customerId: n }.
    return this.http.post<{ success: boolean; customerId: number }>('/api/customers', customer).pipe(
      map(res => ({ customerId: res.customerId }))
    );
  }
}
