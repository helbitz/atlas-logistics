
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-inspection-list',
  imports: [CommonModule, MatButtonModule, MatCardModule],
  templateUrl: './inspection-list.component.html',
})
export class InspectionListComponent {}
