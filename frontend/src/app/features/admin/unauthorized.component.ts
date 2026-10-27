import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-unauthorized',
  imports: [CommonModule, RouterLink],
  template: `
    <div class="page" style="text-align:center;padding:48px;">
      <h1>Unauthorized</h1>
      <p>You do not have permission to view this page.</p>
      <a mat-raised-button color="primary" routerLink="/dashboard">Go to dashboard</a>
    </div>
  `
})
export class UnauthorizedComponent {}
