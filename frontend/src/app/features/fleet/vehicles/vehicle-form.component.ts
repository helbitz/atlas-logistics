
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { RouterLink, Router } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { VehicleService } from '../../../core/services/vehicle.service';

@Component({
  selector: 'app-vehicle-form',
  imports: [CommonModule, FormsModule, RouterLink, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule, MatSelectModule],
  templateUrl: './vehicle-form.component.html',
})
export class VehicleFormComponent {
  form = { licensePlate:'', vin:'', make:'', model:'', year:new Date().getFullYear(), type:'Truck', maxWeightKg:0, volumeCubicMeters:0, fuelType:'Diesel' };

  constructor(private vehicleService: VehicleService, private router: Router) {}

  save(): void {
    this.vehicleService.createVehicle(this.form as any).subscribe(() => this.router.navigate(['/fleet/vehicles']));
  }
}
