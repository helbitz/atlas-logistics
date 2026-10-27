
import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterLink, Router, ActivatedRoute } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { VehicleService } from '../../../core/services/vehicle.service';
import { NotificationService } from '../../../core/services/notification.service';
import type { Vehicle } from '../../../core/models';

@Component({
  selector: 'app-vehicle-form',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule, MatSelectModule],
  templateUrl: './vehicle-form.component.html',
})
export class VehicleFormComponent implements OnInit {
  /** Set when the route is fleet/vehicles/:id/edit — switches the form to PUT semantics. */
  vehicleId: number | null = null;

  form: VehicleFormModel = { licensePlate:'', vin:'', make:'', model:'', year:new Date().getFullYear(), type:'Truck', maxWeightKg:0, volumeCubicMeters:0, fuelType:'Diesel' };

  constructor(
    private vehicleService: VehicleService,
    private router: Router,
    private route: ActivatedRoute,
    private notifications: NotificationService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.vehicleId = Number(id);
      this.vehicleService.getVehicle(this.vehicleId).subscribe({
        next: (v) => this.patchForm(v),
        error: () => this.notifications.show('Load vehicle failed.', 'error')
      });
    }
  }

  private patchForm(v: Vehicle): void {
    this.form = {
      licensePlate: v.licensePlate,
      vin: v.vin,
      make: v.make,
      model: v.model,
      year: v.year,
      type: v.type,
      maxWeightKg: v.maxWeightKg,
      volumeCubicMeters: v.volumeCubicMeters ?? 0,
      fuelType: v.fuelType ?? 'Diesel',
    };
  }

  save(): void {
    if (this.vehicleId) {
      this.vehicleService.updateVehicle(this.vehicleId, this.form).subscribe({
        next: () => { this.notifications.show('Vehicle updated.', 'success'); this.router.navigate(['/fleet/vehicles']); },
        error: () => this.notifications.show('Update vehicle failed.', 'error')
      });
    } else {
      this.vehicleService.createVehicle(this.form).subscribe({
        next: () => { this.notifications.show('Vehicle created.', 'success'); this.router.navigate(['/fleet/vehicles']); },
        error: () => this.notifications.show('Create vehicle failed.', 'error')
      });
    }
  }
}

/** Payload shape accepted by both CreateVehicleCommand and UpdateVehicleCommand. */
interface VehicleFormModel extends Partial<Vehicle> {
  licensePlate: string;
  vin: string;
  make: string;
  model: string;
}
