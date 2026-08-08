import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-settings',
  imports: [CommonModule, FormsModule, MatButtonModule, MatCardModule, MatFormFieldModule, MatInputModule],
  templateUrl: './settings.component.html',
})
export class SettingsComponent implements OnInit {
  name = '';
  email = '';

  constructor(public auth: AuthService) {}

  ngOnInit(): void {
    const user = this.auth.user();
    this.name = user?.fullName || '';
    this.email = user?.email || '';
  }

  save(): void {
    alert('Settings saved locally for now.');
  }
}
