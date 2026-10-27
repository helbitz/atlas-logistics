import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpErrorResponse } from '@angular/common/http';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { AuthService } from '../../core/services/auth.service';
import { NotificationService } from '../../core/services/notification.service';
import { ProfileService } from '../../core/services/profile.service';

@Component({
  selector: 'app-settings',
  imports: [
    CommonModule,
    FormsModule,
    MatButtonModule,
    MatCardModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
  ],
  templateUrl: './settings.component.html',
})
export class SettingsComponent implements OnInit {
  private readonly profile = inject(ProfileService);
  private readonly notifications = inject(NotificationService);
  private readonly auth = inject(AuthService);

  protected readonly loading = signal(true);
  protected readonly saving = signal(false);
  protected readonly loadError = signal<string | null>(null);
  protected readonly email = signal('');
  protected readonly roles = signal<string[]>([]);
  protected readonly organizationId = signal<number | null>(null);

  /** Editable fields. Email is read-only: changing a login needs a verification flow. */
  protected readonly form = {
    firstName: '',
    lastName: '',
    phoneNumber: '',
    preferredLanguage: '',
    timeZone: '',
  };

  ngOnInit(): void {
    this.load();
  }

  private load(): void {
    this.loading.set(true);
    this.profile.me().subscribe({
      next: p => {
        this.form.firstName = p.firstName ?? '';
        this.form.lastName = p.lastName ?? '';
        this.form.phoneNumber = p.phoneNumber ?? '';
        this.form.preferredLanguage = p.preferredLanguage ?? '';
        this.form.timeZone = p.timeZone ?? '';
        this.email.set(p.email);
        this.roles.set(p.roles ?? []);
        this.organizationId.set(p.organizationId ?? null);
        this.loadError.set(null);
        this.loading.set(false);
      },
      error: err => {
        this.loading.set(false);
        this.loadError.set(this.describe(err));
      },
    });
  }

  protected save(): void {
    if (!this.form.firstName.trim() || !this.form.lastName.trim()) {
      this.notifications.show('First and last name are required.', 'error');
      return;
    }

    this.saving.set(true);
    this.profile
      .update({
        firstName: this.form.firstName.trim(),
        lastName: this.form.lastName.trim(),
        phoneNumber: this.form.phoneNumber.trim() || null,
        preferredLanguage: this.form.preferredLanguage.trim() || null,
        timeZone: this.form.timeZone.trim() || null,
      })
      .subscribe({
        next: updated => {
          // Keep the header/greeting in step with what the server now holds.
          this.auth.patchUser(updated);
          this.saving.set(false);
          this.notifications.show('Profile updated.', 'success');
        },
        error: err => {
          this.saving.set(false);
          this.notifications.show('Could not save your profile.', 'error', this.describe(err));
        },
      });
  }

  private describe(err: HttpErrorResponse): string {
    if (err.status === 0) return 'The API is unreachable. Is the backend running?';
    return err.error?.message ?? `Request failed with status ${err.status}.`;
  }
}
