
import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { firstValueFrom } from 'rxjs';
import { TrackingService } from '../../core/services/tracking.service';
import { AuthService } from '../../core/services/auth.service';
import { ApiService } from '../../core/services/api.service';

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
export class TrackingMapComponent implements OnInit, OnDestroy {
  private tracking = inject(TrackingService);
  private auth = inject(AuthService);
  private api = inject(ApiService);

  mapLoaded = false;
  simulating = false;
  vehicles: MapVehicle[] = [
    { id: 1, licensePlate: 'TRK-001', latitude: 40.7128, longitude: -74.0060, speed: 55, status: 'Active' },
    { id: 2, licensePlate: 'VAN-003', latitude: 40.7580, longitude: -73.9855, speed: 0, status: 'Idle' },
    { id: 3, licensePlate: 'TRK-007', latitude: 40.6892, longitude: -74.0445, speed: 42, status: 'Active' },
  ];

  private map: any;
  private markers = new Map<number, any>();
  private leafletLoaded = false;

  ngOnInit(): void {
    this.loadLeaflet(() => {
      this.initMap();
      this.connectRealtime();
    });
  }

  private loadLeaflet(onReady: () => void): void {
    if (typeof (window as any).L !== 'undefined') {
      this.leafletLoaded = true;
      onReady();
      return;
    }
    const link = document.createElement('link');
    link.rel = 'stylesheet';
    link.href = 'https://unpkg.com/leaflet@1.9.4/dist/leaflet.css';
    document.head.appendChild(link);

    const script = document.createElement('script');
    script.src = 'https://unpkg.com/leaflet@1.9.4/dist/leaflet.js';
    script.onload = () => {
      this.leafletLoaded = true;
      onReady();
    };
    document.head.appendChild(script);
  }

  private initMap(): void {
    const L = (window as any).L;
    if (!L) return;

    this.map = L.map('tracking-map').setView([40.7128, -74.0060], 12);
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap contributors',
    }).addTo(this.map);

    this.vehicles.forEach((v) => this.renderMarker(L, v));
    this.mapLoaded = true;
  }

  private markerIcon(L: any, status: string): any {
    return L.divIcon({
      html: `<div style="background:${status === 'Active' ? '#22c55e' : '#f59e0b'};width:16px;height:16px;border-radius:50%;border:3px solid white;box-shadow:0 2px 8px rgba(0,0,0,0.3);"></div>`,
      className: 'vehicle-marker',
      iconSize: [16, 16],
    });
  }

  private renderMarker(L: any, v: MapVehicle): void {
    const marker = L.marker([v.latitude, v.longitude], { icon: this.markerIcon(L, v.status) })
      .addTo(this.map)
      .bindPopup(`<strong>${v.licensePlate}</strong><br>Status: ${v.status}<br>Speed: ${v.speed} km/h`);
    this.markers.set(v.id, marker);
  }

  private connectRealtime(): void {
    const token = this.auth.token();
    if (!token) return;

    this.tracking.startConnection(token);
    this.tracking.onFleetUpdate((update) => this.updateVehicle(update));
  }

  private updateVehicle(update: { vehicleId: number; latitude: number; longitude: number }): void {
    const L = (window as any).L;
    if (!L || !this.map) return;

    let v = this.vehicles.find((x) => x.id === update.vehicleId);
    if (!v) {
      // Unknown vehicle arrived via telemetry; create a placeholder entry.
      v = {
        id: update.vehicleId,
        licensePlate: `VEH-${update.vehicleId}`,
        latitude: update.latitude,
        longitude: update.longitude,
        speed: 0,
        status: 'Active',
      };
      this.vehicles = [...this.vehicles, v];
      this.renderMarker(L, v);
      return;
    }

    v.latitude = update.latitude;
    v.longitude = update.longitude;
    const marker = this.markers.get(v.id);
    if (marker) {
      marker.setLatLng([update.latitude, update.longitude]);
      marker.setPopupContent(`<strong>${v.licensePlate}</strong><br>Status: ${v.status}<br>Speed: ${v.speed} km/h`);
    }
  }

  /**
   * Dev helper: nudge each seeded vehicle's position and push it through the real
   * telemetry ingestion endpoint, so the live map can be exercised without a GPS device.
   * Also updates markers locally so movement is visible even if SignalR isn't connected.
   */
  async simulateTelemetry(): Promise<void> {
    if (this.simulating) return;
    this.simulating = true;
    try {
      for (const v of this.vehicles) {
        // Random walk within ~1.1km (0.01 deg) of the current position.
        const lat = Math.max(-89, Math.min(89, v.latitude + (Math.random() - 0.5) * 0.02));
        const lng = Math.max(-179, Math.min(179, v.longitude + (Math.random() - 0.5) * 0.02));
        const speed = v.status === 'Idle' ? 0 : Math.round(20 + Math.random() * 60);

        v.latitude = lat;
        v.longitude = lng;
        v.speed = speed;
        const marker = this.markers.get(v.id);
        if (marker) {
          marker.setLatLng([lat, lng]);
          marker.setPopupContent(`<strong>${v.licensePlate}</strong><br>Status: ${v.status}<br>Speed: ${v.speed} km/h`);
        }

        try {
          await firstValueFrom(
            this.api.post('/telemetry/ingest', {
              vehicleId: v.id,
              latitude: lat,
              longitude: lng,
              speedKmh: speed,
            })
          );
        } catch {
          // Ingestion may 404 if the vehicle id doesn't exist in the DB; ignore for the demo.
        }
      }
    } finally {
      this.simulating = false;
    }
  }

  ngOnDestroy(): void {
    this.tracking.stopConnection();
  }
}
