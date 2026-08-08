
import { Injectable, signal } from '@angular/core';
import * as signalR from '@microsoft/signalr';
import type { VehicleTelemetry } from '../models';

@Injectable({ providedIn: 'root' })
export class TrackingService {
  private _connection = signal<signalR.HubConnection | null>(null);
  readonly connection = this._connection.asReadonly();

  async startConnection(token: string): Promise<void> {
    if (!token) return;

    const connection = new signalR.HubConnectionBuilder()
      .withUrl('/tracking-hub', {
        accessTokenFactory: () => token
      })
      .withAutomaticReconnect()
      .build();

    try {
      await connection.start();
      this._connection.set(connection);

      connection.onreconnected(async () => {
        await connection.invoke('SubscribeToFleet');
      });

      await connection.invoke('SubscribeToFleet');
    } catch (err) {
      console.error('SignalR connection failed:', err);
    }
  }

  clearHandlers(): void {
    const conn = this._connection();
    if (!conn) return;
    conn.off('FleetMapUpdate');
    conn.off('VehiclePositionUpdate');
  }

  /** Register a handler for org-scoped fleet position updates. */
  onFleetUpdate(callback: (update: { vehicleId: number; latitude: number; longitude: number }) => void): void {
    const conn = this._connection();
    if (!conn) return;
    this.clearHandlers();
    conn.on('FleetMapUpdate', (data: any) => {
      callback({ vehicleId: data.vehicleId, latitude: data.latitude, longitude: data.longitude });
    });
  }

  subscribeToVehicle(vehicleId: number, callback: (telemetry: VehicleTelemetry) => void): void {
    const conn = this._connection();
    if (!conn) return;
    this.clearHandlers();
    conn.on('VehiclePositionUpdate', (data: any) => {
      callback({
        vehicleId: data.vehicleId,
        latitude: data.latitude,
        longitude: data.longitude,
        speedKmh: data.speed,
        heading: 0,
        fuelLevelPercent: 0,
        isEngineOn: true,
        timestamp: new Date(),
      });
    });

    conn.invoke('SubscribeToVehicle', vehicleId).catch(console.error);
  }

  stopConnection(): void {
    const conn = this._connection();
    if (conn) {
      conn.stop();
      this._connection.set(null);
    }
  }
}
