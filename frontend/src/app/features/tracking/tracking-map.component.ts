import { AfterViewInit, Component, OnDestroy, inject, signal } from '@angular/core';
import { isDevMode } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { firstValueFrom } from 'rxjs';
import { TrackingService } from '../../core/services/tracking.service';
import { AuthService } from '../../core/services/auth.service';
import { ApiService } from '../../core/services/api.service';
import { VehicleService } from '../../core/services/vehicle.service';
import { NotificationService } from '../../core/services/notification.service';
import { randomWalk } from '../../core/util/geo.util';

interface MapVehicle {
  id: number;
  licensePlate: string;
  latitude: number;
  longitude: number;
  speed: number;
  status: string;
}

@Component({
  selector: 'app-tracking-map',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatIconModule, MatChipsModule],
  templateUrl: './tracking-map.component.html',
  styleUrl: './tracking-map.component.scss',
})
export class TrackingMapComponent implements AfterViewInit, OnDestroy {
  private tracking = inject(TrackingService);
  private auth = inject(AuthService);
  private api = inject(ApiService);
  private vehicleService = inject(VehicleService);
  private notifications = inject(NotificationService);

  readonly devMode = isDevMode();

  mapLoaded = signal(false);
  loadError = signal<string | null>(null);
  connected = signal(false);
  simulating = false;

  /** Starts empty on purpose — the fleet comes from /api/vehicles, never from sample rows. */
  vehicles: MapVehicle[] = [];

  private map: any;
  private markers = new Map<number, any>();

  /**
   * The map container only exists after the view is rendered. Initialising during
   * ngOnInit threw "Map container not found" whenever Leaflet was already cached,
   * because the CDN-callback path that used to defer initialisation was skipped.
   */
  ngAfterViewInit(): void {
    void this.bootstrap();
  }

  private async bootstrap(): Promise<void> {
    try {
      await this.ensureLeaflet();
    } catch {
      this.loadError.set('Map library could not be loaded — check the connection to unpkg.com.');
      return;
    }

    this.initMap();
    await this.loadFleet();
    await this.connectRealtime();
  }

  private ensureLeaflet(): Promise<void> {
    if (typeof (window as any).L !== 'undefined') return Promise.resolve();

    return new Promise<void>((resolve, reject) => {
      const link = document.createElement('link');
      link.rel = 'stylesheet';
      link.href = 'https://unpkg.com/leaflet@1.9.4/dist/leaflet.css';
      document.head.appendChild(link);

      const script = document.createElement('script');
      script.src = 'https://unpkg.com/leaflet@1.9.4/dist/leaflet.js';
      script.onload = () => resolve();
      script.onerror = () => reject(new Error('leaflet failed to load'));
      document.head.appendChild(script);
    });
  }

  private initMap(): void {
    const leaflet = (window as any).L;
    if (!leaflet || this.map) return;

    this.map = leaflet.map('tracking-map').setView([40.7128, -74.006], 12);
    leaflet.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap contributors',
    }).addTo(this.map);
    this.mapLoaded.set(true);
  }

  private async loadFleet(): Promise<void> {
    try {
      const page = await firstValueFrom(this.vehicleService.getVehicles(1, 200));
      this.vehicles = (page?.items ?? [])
        .filter(v => v.currentLatitude != null && v.currentLongitude != null)
        .map(v => ({
          id: v.id,
          licensePlate: v.licensePlate,
          latitude: v.currentLatitude as number,
          longitude: v.currentLongitude as number,
          speed: 0,
          status: v.status,
        }));

      this.renderAll();

      if (!this.vehicles.length) {
        this.loadError.set('No vehicles with a known position yet — markers appear once devices report GPS.');
      } else {
        this.loadError.set(null);
      }
    } catch {
      this.loadError.set('Could not load the fleet from the server.');
    }
  }

  private renderAll(): void {
    if (!this.map) return;
    this.markers.forEach(m => m.remove());
    this.markers.clear();
    this.vehicles.forEach(v => this.renderMarker(v));
  }

  /**
   * Awaiting the connection before subscribing matters: the handler used to be attached
   * while the connection was still null, so live positions never arrived.
   */
  private async connectRealtime(): Promise<void> {
    if (!this.auth.token()) return;

    const connected = await this.tracking.startConnection();
    this.connected.set(connected);

    if (connected) {
      this.tracking.onFleetUpdate(update => this.applyPosition(update));
    } else {
      this.notifications.show('Live tracking unavailable — could not reach the tracking hub.', 'error');
    }
  }

  async refresh(): Promise<void> {
    await this.loadFleet();
  }

  private markerIcon(leaflet: any, status: string): any {
    const colour = status === 'Active' ? '#22c55e' : '#f59e0b';
    return leaflet.divIcon({
      html: `<div style="background:${colour};width:16px;height:16px;border-radius:50%;border:3px solid white;box-shadow:0 2px 8px rgba(0,0,0,0.3);"></div>`,
      className: 'vehicle-marker',
      iconSize: [16, 16],
    });
  }

  private popupHtml(v: MapVehicle): string {
    return `<strong>${v.licensePlate}</strong><br>Status: ${v.status}<br>Speed: ${v.speed} km/h`;
  }

  private renderMarker(v: MapVehicle): void {
    const leaflet = (window as any).L;
    if (!leaflet || !this.map) return;

    const marker = leaflet.marker([v.latitude, v.longitude], { icon: this.markerIcon(leaflet, v.status) })
      .addTo(this.map)
      .bindPopup(this.popupHtml(v));
    this.markers.set(v.id, marker);
  }

  private applyPosition(update: { vehicleId: number; latitude: number; longitude: number }): void {
    let v = this.vehicles.find(x => x.id === update.vehicleId);
    if (!v) {
      v = {
        id: update.vehicleId,
        licensePlate: `VEH-${update.vehicleId}`,
        latitude: update.latitude,
        longitude: update.longitude,
        speed: 0,
        status: 'Active',
      };
      this.vehicles = [...this.vehicles, v];
      this.renderMarker(v);
      return;
    }

    v.latitude = update.latitude;
    v.longitude = update.longitude;
    const marker = this.markers.get(v.id);
    if (marker) {
      marker.setLatLng([update.latitude, update.longitude]);
      marker.setPopupContent(this.popupHtml(v));
    }
  }

  /**
   * Dev-only helper: nudge each vehicle and push it through the real ingest endpoint so
   * the map can be exercised without GPS hardware. Hidden outside dev mode and it
   * surfaces failures instead of swallowing them.
   */
  async simulateTelemetry(): Promise<void> {
    if (this.simulating || !this.devMode) return;
    this.simulating = true;
    let failures = 0;

    try {
      for (const v of this.vehicles) {
        const { latitude: lat, longitude: lng } = randomWalk(v.latitude, v.longitude, 0.02);
        const speed = v.status === 'Idle' ? 0 : Math.round(20 + Math.random() * 60);

        v.latitude = lat;
        v.longitude = lng;
        v.speed = speed;
        const marker = this.markers.get(v.id);
        if (marker) {
          marker.setLatLng([lat, lng]);
          marker.setPopupContent(this.popupHtml(v));
        }

        try {
          await firstValueFrom(this.api.post('/Telemetry/ingest', {
            vehicleId: v.id,
            latitude: lat,
            longitude: lng,
            speedKmh: speed,
          }));
        } catch {
          failures++;
        }
      }
    } finally {
      this.simulating = false;
      if (failures) {
        this.notifications.show(`${failures} simulated position(s) were rejected by the ingest endpoint.`, 'error');
      }
    }
  }

  ngOnDestroy(): void {
    void this.tracking.stopConnection();
    this.markers.forEach(m => m.remove());
    this.markers.clear();
    this.map?.remove();
    this.map = undefined;
  }
}
