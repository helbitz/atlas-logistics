import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatTableModule } from '@angular/material/table';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { AuthService } from '../../core/services/auth.service';
import { User } from '../../core/models';

interface UserRow extends User {
  isActive: boolean;
}

@Component({
  selector: 'app-user-management',
  imports: [CommonModule, MatButtonModule, MatCardModule, MatTableModule, MatIconModule, MatChipsModule, MatDialogModule],
  templateUrl: './user-management.component.html',
})
export class UserManagementComponent implements OnInit {
  users: UserRow[] = [];
  displayedColumns = ['name', 'email', 'role', 'status', 'actions'];

  constructor(public auth: AuthService, private dialog: MatDialog) {}

  ngOnInit(): void {
    const current = this.auth.user();
    this.users = current
      ? [
          {
            id: current.id,
            firstName: current.firstName,
            lastName: current.lastName,
            fullName: current.fullName,
            email: current.email,
            phoneNumber: current.phoneNumber,
            profilePictureUrl: current.profilePictureUrl,
            roles: current.roles,
            organizationId: current.organizationId,
            isActive: true,
          },
        ]
      : [];
  }

  toggleStatus(user: UserRow): void {
    user.isActive = !user.isActive;
    alert(`${user.fullName} is now ${user.isActive ? 'active' : 'inactive'}.`);
  }

  editRoles(user: UserRow): void {
    const next = prompt('Enter comma-separated roles:', user.roles.join(','));
    if (next !== null) {
      user.roles = next.split(',').map(s => s.trim()).filter(Boolean);
      alert('Roles updated locally.');
    }
  }
}
