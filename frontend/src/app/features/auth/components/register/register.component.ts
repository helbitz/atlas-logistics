
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';
import { MatInputModule } from '@angular/material/input';
import { MatButtonModule } from '@angular/material/button';
import { MatFormFieldModule } from '@angular/material/form-field';

@Component({
  selector: 'app-register',
  imports: [FormsModule, RouterLink, MatInputModule, MatButtonModule, MatFormFieldModule],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss',
})
export class RegisterComponent {
  firstName = '';
  lastName = '';
  email = '';
  password = '';
  confirmPassword = '';
  error = '';
  
  private authService = inject(AuthService);
  readonly loading = this.authService.loading;

  async register(): Promise<void> {
    this.error = '';
    if (this.password !== this.confirmPassword) {
      this.error = 'Passwords do not match';
      return;
    }
    const success = await this.authService.register(this.firstName, this.lastName, this.email, this.password);
    if (!success) this.error = 'Registration failed. Please try again.';
  }
}
