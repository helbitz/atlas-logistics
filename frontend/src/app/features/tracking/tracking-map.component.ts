
import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';

@Component({
  selector: 'app-tracking-map',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatIconModule, MatChipsModule],
  templateUrl: './tracking-map.component.html',
  styleUrl: './tracking-map.component.scss',
})
export class TrackingMapComponent implements OnInit, OnDestroy {
  mapLoaded = false;

  vehicles = [
    { id:1, licensePlate:'TRK-001', latitude:40.7128, longitude:-74.0060, speed:55, status:'Active' },
    { id:2, licensePlate:'VAN-003', latitude:40.7580, longitude:-73.9855, speed:0, status:'Idle' },
    { id:3, licensePlate:'TRK-007', latitude:40.6892, longitude:-74.0445, speed:42, status:'Active' },
  ];

  ngOnInit(): void {
    // Load Leaflet dynamically
    const link = document.createElement('link');
    link.rel = 'stylesheet';
    link.href = 'https://unpkg.com/leaflet@1.9.4/dist/leaflet.css';
    document.head.appendChild(link);

    const script = document.createElement('script');
    script.src = 'https://unpkg.com/leaflet@1.9.4/dist/leaflet.js';
    script.onload = () => { this.initMap(); };
    document.head.appendChild(script);
  }

  initMap(): void {
    if (typeof L === 'undefined') return;
    
    const map = L.map('tracking-map').setView([40.7128, -74.0060], 12);
    
    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; OpenStreetMap contributors'
    }).addTo(map);

    this.vehicles.forEach(v => {
      const icon = L.divIcon({
        html: `<div style="background:${v.status === 'Active' ? '#22c55e' : '#f59e0b'};width:16px;height:16px;border-radius:50%;border:3px solid white;box-shadow:0 2px 8px rgba(0,0,0,0.3);"></div>`,
        className: 'vehicle-marker',
        iconSize: [16, 16],
      });

      L.marker([v.latitude, v.longitude], { icon })
        .addTo(map)
        .bindPopup(`<strong>${v.licensePlate}</strong><br>Status: ${v.status}<br>Speed: ${v.speed} km/h`);
    });

    this.mapLoaded = true;
  }

  ngOnDestroy(): void {}
}
