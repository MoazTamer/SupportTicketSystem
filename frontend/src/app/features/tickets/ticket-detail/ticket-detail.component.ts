import { Component, Input, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { finalize } from 'rxjs';

import { TicketService } from '../../../core/services/ticket.service';
import { UserService } from '../../../core/services/user.service';
import { AuthService } from '../../../core/services/auth.service';
import { NotificationService } from '../../../core/services/notification.service';
import { TICKET_PRIORITIES, TicketDetail, TicketStatus, User } from '../../../core/models';
import { getAvailableStatusTransitions } from '../../../core/models/ticket-transitions.util';
import { StatusChipComponent } from '../../../shared/components/status-chip/status-chip.component';
import { ReadableEnumPipe } from '../../../shared/pipes/readable-enum.pipe';

@Component({
  selector: 'app-ticket-detail',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTabsModule,
    MatFormFieldModule,
    MatSelectModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatDividerModule,
    MatDatepickerModule,
    MatNativeDateModule,
    StatusChipComponent,
    ReadableEnumPipe
  ],
  templateUrl: './ticket-detail.component.html',
  styleUrl: './ticket-detail.component.scss'
})
export class TicketDetailComponent implements OnInit {
  @Input() id!: string; // bound from the route param via withComponentInputBinding()

  private ticketService = inject(TicketService);
  private userService = inject(UserService);
  private fb = inject(FormBuilder);
  private notifications = inject(NotificationService);
  authService = inject(AuthService);

  readonly priorities = TICKET_PRIORITIES;
  readonly today = new Date();

  loading = true;
  ticket: TicketDetail | null = null;
  agents: User[] = [];

  statusSaving = false;
  prioritySaving = false;
  assignSaving = false;
  commentSaving = false;
  timeEntrySaving = false;

  priorityControl = this.fb.nonNullable.control('');
  assignControl = this.fb.nonNullable.control<number | null>(null);

  commentForm = this.fb.nonNullable.group({
    content: ['', [Validators.required, Validators.maxLength(2000)]]
  });

  timeEntryForm = this.fb.nonNullable.group({
    workDate: [new Date(), [Validators.required]],
    durationMinutes: [30, [Validators.required, Validators.min(1), Validators.max(1440)]],
    description: ['']
  });

  ngOnInit(): void {
    this.loadTicket();

    if (this.authService.hasRole('Admin')) {
      this.userService.getAgents().subscribe((agents) => (this.agents = agents));
    }
  }

  get availableStatusTransitions(): TicketStatus[] {
    if (!this.ticket) return [];
    const role = this.authService.role();
    if (!role) return [];
    return getAvailableStatusTransitions(role, this.ticket.status);
  }

  get canChangePriority(): boolean {
    return this.authService.hasRole('Admin');
  }

  get canAssign(): boolean {
    return this.authService.hasRole('Admin');
  }

  get canLogTime(): boolean {
    return this.authService.hasRole('Admin', 'SupportAgent');
  }

  loadTicket(): void {
    this.loading = true;
    this.ticketService.getById(Number(this.id)).subscribe({
      next: (ticket) => {
        this.ticket = ticket;
        this.priorityControl.setValue(ticket.priority, { emitEvent: false });
        this.assignControl.setValue(ticket.assignedAgentId, { emitEvent: false });
        this.loading = false;
      },
      error: () => (this.loading = false)
    });
  }

  changeStatus(status: TicketStatus): void {
    if (!this.ticket) return;
    this.statusSaving = true;
    this.ticketService
      .updateStatus(this.ticket.id, { status, rowVersion: this.ticket.rowVersion })
      .pipe(finalize(() => (this.statusSaving = false)))
      .subscribe({
        next: (updated) => {
          this.ticket = updated;
          this.notifications.showSuccess(`Status changed to ${status}.`);
        }
      });
  }

  savePriority(): void {
    if (!this.ticket) return;
    this.prioritySaving = true;
    this.ticketService
      .updatePriority(this.ticket.id, { priority: this.priorityControl.value as any, rowVersion: this.ticket.rowVersion })
      .pipe(finalize(() => (this.prioritySaving = false)))
      .subscribe({
        next: (updated) => {
          this.ticket = updated;
          this.notifications.showSuccess('Priority updated.');
        }
      });
  }

  saveAssignment(): void {
    if (!this.ticket || this.assignControl.value === null) return;
    this.assignSaving = true;
    this.ticketService
      .assign(this.ticket.id, { agentUserId: this.assignControl.value, rowVersion: this.ticket.rowVersion })
      .pipe(finalize(() => (this.assignSaving = false)))
      .subscribe({
        next: (updated) => {
          this.ticket = updated;
          this.notifications.showSuccess('Ticket assigned.');
        }
      });
  }

  submitComment(): void {
    if (!this.ticket || this.commentForm.invalid) {
      this.commentForm.markAllAsTouched();
      return;
    }
    this.commentSaving = true;
    this.ticketService
      .addComment(this.ticket.id, this.commentForm.getRawValue().content)
      .pipe(finalize(() => (this.commentSaving = false)))
      .subscribe({
        next: () => {
          this.commentForm.reset({ content: '' });
          this.loadTicket(); // re-fetch to refresh comments + timeline together
        }
      });
  }

  submitTimeEntry(): void {
    if (!this.ticket || this.timeEntryForm.invalid) {
      this.timeEntryForm.markAllAsTouched();
      return;
    }
    const { workDate, durationMinutes, description } = this.timeEntryForm.getRawValue();
    const isoDate = (workDate instanceof Date ? workDate : new Date(workDate)).toISOString().slice(0, 10);

    this.timeEntrySaving = true;
    this.ticketService
      .addTimeEntry(this.ticket.id, isoDate, durationMinutes, description || undefined)
      .pipe(finalize(() => (this.timeEntrySaving = false)))
      .subscribe({
        next: () => {
          this.timeEntryForm.reset({ workDate: new Date(), durationMinutes: 30, description: '' });
          this.notifications.showSuccess('Time logged.');
          this.loadTicket();
        }
      });
  }

  formatMinutes(totalMinutes: number): string {
    const hours = Math.floor(totalMinutes / 60);
    const minutes = totalMinutes % 60;
    if (hours === 0) return `${minutes}m`;
    return `${hours}h ${minutes}m`;
  }
}
