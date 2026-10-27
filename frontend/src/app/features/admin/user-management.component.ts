import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatCardModule } from '@angular/material/card';
import { MatChipsModule } from '@angular/material/chips';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatTableModule } from '@angular/material/table';
import { ProfileService } from '../../core/services/profile.service';
import { UserProfile } from '../../core/models';
import { PreviewNoticeComponent } from '../../shared/components/preview-notice.component';

/**
 * There is no users API: no list, no invite, no role change, no deactivation. Rather than
 * render buttons that mutate an array in memory and announce success, this page shows the
 * one account the API can describe — the caller — and states what is missing.
 */
@Component({
  selector: 'app-user-management',
  imports: [CommonModule, MatCardModule, MatTableModule, MatChipsModule, MatProgressSpinnerModule, PreviewNoticeComponent],
  templateUrl: './user-management.component.html',
})
export class UserManagementComponent implements OnInit {
  private readonly profileService = inject(ProfileService);

  protected readonly rows = signal<UserProfile[]>([]);
  protected readonly loading = signal(true);
  protected readonly failed = signal(false);
  protected readonly displayedColumns = ['name', 'email', 'role', 'status'];

  ngOnInit(): void {
    this.profileService.me().subscribe({
      next: profile => {
        this.rows.set([profile]);
        this.loading.set(false);
      },
      error: () => {
        this.failed.set(true);
        this.loading.set(false);
      },
    });
  }
}
