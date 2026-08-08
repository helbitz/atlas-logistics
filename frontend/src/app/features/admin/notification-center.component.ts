import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { NotificationService } from '../../core/services/notification.service';

@Component({
  selector: 'app-notification-center',
  imports: [CommonModule],
  template: `
    @if (!notifications.items().length) {
      <div class="empty">No notifications.</div>
    } @else {
      @for (n of notifications.items(); track n.id) {
        <div class="notification-item {{ n.type }}" (click)="notifications.dismiss(n.id)">
          <div class="notification-message">{{ n.message }}</div>
          @if (n.detail) { <div class="notification-detail">{{ n.detail }}</div> }
        </div>
      }
    }
  `,
  styles: [`
    .notification-panel { position: fixed; top: 16px; right: 16px; z-index: 2000; display: flex; flex-direction: column; gap: 8px; width: 320px; }
    .notification-item { background: #fff; border-left: 4px solid #6366f1; padding: 12px; border-radius: 6px; box-shadow: 0 6px 16px rgba(0,0,0,0.12); cursor: pointer; }
    .notification-item.success { border-left-color: #22c55e; }
    .notification-item.error { border-left-color: #ef4444; }
    .notification-message { font-weight: 600; font-size: 14px; }
    .notification-detail { color: #666; font-size: 12px; margin-top: 4px; }
    .empty { color: #666; padding: 12px; background: #fff; border-radius: 6px; }
  `],
  standalone: true,
})
export class NotificationCenterComponent {
  constructor(public notifications: NotificationService) {}
}
