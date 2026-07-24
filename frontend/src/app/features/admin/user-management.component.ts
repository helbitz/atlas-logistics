
import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';

@Component({
  selector: 'app-user-management',
  imports: [CommonModule, MatButtonModule, MatCardModule],
  templateUrl: './user-management.component.html',
})
export class UserManagementComponent {}
