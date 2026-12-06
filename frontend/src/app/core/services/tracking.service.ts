import { Injectable, inject, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import { AuthService } from './auth.service';
import { environment } from '../../../environments/environment';

/**
 * Live tracking hub client.
 *
 * The access token is read lazily through AuthService: a snapshot taken at connect time
 * went stale after the first refresh and every auto-reconnect then failed authentication.
 */
@Injectable({ providedIn: 'root' })
export class TrackingService {
  private auth = inject(AuthService);
  private _connection = signal<signalR.HubConnection | null>(null);
  readonly connection = this._connection.asReadonly();

  /** True while the underlying SignalR connection is running. */
  readonly connected = signal(false);

  async startConnection(): Promise<boolean> {
    // The static demo has no SignalR hub. Report the map as available so the page
    // renders the mock fleet without spending time failing a websocket handshake on
    // GitHub Pages (which has no /tracking-hub endpoint).
    if (environment.demo) {
      this.connected.set(true);
      return true;
    }

    if (!this.auth.token()) return false;

    // Re-use a live connection instead of stacking a second one on route re-entry.
    if (this._connection() && this._connection()!.state === signalR.HubConnectionState.Connected) {
      return true;
    }

    const connection = new signalR.HubConnectionBuilder()
      .withUrl('/tracking-hub', { accessTokenFactory: () => this.auth.token() ?? '' })
      .withAutomaticReconnect([0, 2000, 5000, 10000])
      .build();

    connection.onreconnecting(() => this.connected.set(false));
    connection.onclose(() => this.connected.set(false));
    await connection.onreconnected(async () => {
      this.connected.set(true);
      await connection.invoke('SubscribeToFleet');
    });

    try {
      await connection.start();
      this._connection.set(connection);
      this.connected.set(true);
      await connection.invoke('SubscribeToFleet');
      return true;
    } catch (err) {
      console.error('SignalR connection failed:', err);
      this.connected.set(false);
      return false;
    }
  }

  clearHandlers(): void {
    const conn = this._connection();
    if (!conn) return;
    conn.off('FleetMapUpdate');
  }

  /** Register a handler for org-scoped fleet position updates. */
  onFleetUpdate(callback: (update: { vehicleId: number; latitude: number; longitude: number }) => void): void {
    const conn = this._connection();
    if (!conn) return;
    conn.off('FleetMapUpdate');
    conn.on('FleetMapUpdate', (data: any) => {
      callback({ vehicleId: data.vehicleId, latitude: data.latitude, longitude: data.longitude });
    });
  }

  /** Per-vehicle detail view; org membership is enforced by the hub. */
  async subscribeToVehicle(vehicleId: number, callback: (data: any) => void): Promise<void> {
    const conn = this._connection();
    if (!conn) return;
    conn.on('VehiclePositionUpdate', callback);
    await conn.invoke('SubscribeToVehicle', vehicleId);
  }

  async stopConnection(): Promise<void> {
    const conn = this._connection();
    if (!conn) return;
    this._connection.set(null);
    try {
      await conn.stop();
    } catch {
      // already closed
    }
    this.connected.set(false);
  }
}
