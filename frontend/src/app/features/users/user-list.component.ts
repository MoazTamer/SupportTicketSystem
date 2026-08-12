import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatChipsModule } from '@angular/material/chips';
import { MatDialog, MatDialogModule } from '@angular/material/dialog';
import { finalize } from 'rxjs';

import { UserService } from '../../core/services/user.service';
import { NotificationService } from '../../core/services/notification.service';
import { User, UserRole } from '../../core/models';
import { ConfirmDialogComponent } from '../../shared/components/confirm-dialog/confirm-dialog.component';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    MatTableModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatSlideToggleModule,
    MatChipsModule,
    MatDialogModule
  ],
  templateUrl: './user-list.component.html',
  styleUrl: './user-list.component.scss'
})
export class UserListComponent implements OnInit {
  private userService = inject(UserService);
  private fb = inject(FormBuilder);
  private notifications = inject(NotificationService);
  private dialog = inject(MatDialog);

  readonly displayedColumns = ['name', 'email', 'role', 'status', 'createdAtUtc'];
  readonly roles: UserRole[] = ['Admin', 'SupportAgent', 'Customer'];

  users: User[] = [];
  loading = true;
  creating = false;
  showCreateForm = false;

  createForm = this.fb.nonNullable.group({
    firstName: ['', Validators.required],
    lastName: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required, Validators.minLength(8)]],
    role: ['Customer' as UserRole, Validators.required]
  });

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading = true;
    this.userService.getAll().subscribe({
      next: (users) => {
        this.users = users;
        this.loading = false;
      },
      error: () => (this.loading = false)
    });
  }

  submitCreate(): void {
    if (this.createForm.invalid) {
      this.createForm.markAllAsTouched();
      return;
    }

    this.creating = true;
    this.userService
      .create(this.createForm.getRawValue())
      .pipe(finalize(() => (this.creating = false)))
      .subscribe({
        next: () => {
          this.notifications.showSuccess('User created.');
          this.createForm.reset({ role: 'Customer' as UserRole });
          this.showCreateForm = false;
          this.load();
        }
      });
  }

  toggleStatus(user: User): void {
    const dialogRef = this.dialog.open(ConfirmDialogComponent, {
      data: {
        title: user.isActive ? 'Deactivate user?' : 'Reactivate user?',
        message: user.isActive
          ? `${user.firstName} ${user.lastName} will no longer be able to log in.`
          : `${user.firstName} ${user.lastName} will be able to log in again.`,
        confirmLabel: user.isActive ? 'Deactivate' : 'Reactivate'
      }
    });

    dialogRef.afterClosed().subscribe((confirmed) => {
      if (!confirmed) return;
      this.userService.setActiveStatus(user.id, !user.isActive).subscribe(() => this.load());
    });
  }
}
