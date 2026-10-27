import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';

/**
 * Banner for pages whose actions are not backed by the API yet.
 *
 * These pages used to answer a save with `alert('Settings saved.')` even though no request
 * was ever sent. Where a real endpoint exists we call it; where it does not, this says so
 * plainly instead of claiming success.
 */
@Component({
  selector: 'app-preview-notice',
  standalone: true,
  imports: [CommonModule, MatIconModule],
  template: `
    <div class="notice" role="status">
      <mat-icon aria-hidden="true">info</mat-icon>
      <div class="body">
        <strong>{{ title }}</strong>
        @if (detail) {
          <p>{{ detail }}</p>
        }
      </div>
    </div>
  `,
  styles: [
    `
      .notice {
        display: flex;
        gap: 12px;
        align-items: flex-start;
        padding: 12px 16px;
        margin-bottom: 16px;
        border: 1px solid #f0c36d;
        border-left: 4px solid #f59e0b;
        background: #fffbeb;
        border-radius: 8px;
        color: #7c4a03;
      }
      .notice mat-icon {
        font-size: 20px;
        width: 20px;
        height: 20px;
        color: #b45309;
      }
      .body p {
        margin: 4px 0 0;
        font-size: 13px;
        line-height: 1.5;
      }
    `,
  ],
})
export class PreviewNoticeComponent {
  @Input() title = 'Preview — not connected to the API';
  @Input() detail = '';
}
