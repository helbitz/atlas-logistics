import { Injectable, signal } from '@angular/core';

export type Notification = { id: number; message: string; type: 'info' | 'success' | 'error'; detail?: string };

@Injectable({ providedIn: 'root' })
export class NotificationService {
  private _items = signal<Notification[]>([]);
  readonly items = this._items.asReadonly();

  show(message: string, type: Notification['type'] = 'info', detail?: string) {
    const item = { id: Date.now() + Math.random(), message, type, detail };
    this._items.update(arr => [item, ...arr]);
    setTimeout(() => this.dismiss(item.id), 4500);
  }

  dismiss(id: number) {
    this._items.update(arr => arr.filter(n => n.id !== id));
  }
}
