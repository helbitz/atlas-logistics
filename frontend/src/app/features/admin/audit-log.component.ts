import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { HttpClient } from '@angular/common/http';

@Component({
  selector: 'app-audit-log',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatChipsModule],
  template: `
    <div class="page">
      <div class="page-header"><h1>Audit Log</h1></div>
      @if (loading()) {
        <p>Loading audit log...</p>
      } @else {
        <mat-card style="padding:0!important;overflow:hidden;">
          <table class="data-table">
            <thead><tr><th>Action</th><th>Entity</th><th>Entity ID</th><th>User</th><th>Created</th></tr></thead>
            <tbody>
              @for (log of logs(); track log.id) {
                <tr>
                  <td><span class="status-dot" [style.background]="getActionColor(log.action)"></span>{{ log.action }}</td>
                  <td>{{ log.entityType }}</td>
                  <td>#{{ log.entityId }}</td>
                  <td>#{{ log.userId }}</td>
                  <td>{{ log.createdAt | date:'short' }}</td>
                </tr>
              }
            </tbody>
          </table>
        </mat-card>
      }
    </div>
  `,
  standalone: true,
})
export class AuditLogComponent {
  logs = signal<any[]>([]);
  loading = signal(true);

  constructor(private http: HttpClient) {}

  ngOnInit(): void {
    this.http.get<{ success: boolean; data: { items: any[] } }>('/api/auditlog').subscribe({
      next: res => { this.logs.set(res.data.items); this.loading.set(false); },
      error: () => { this.loading.set(false); }
    });
  }

  getActionColor(action: string): string {
    const colors: Record<string,string> = { 'Created':'#22c55e', 'Updated':'#3b82f6', 'Deleted':'#ef4444' };
    return colors[action] || '#6b7280';
  }
}
