import { Component, OnInit, ViewChild, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatSort, MatSortModule, Sort } from '@angular/material/sort';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { debounceTime, distinctUntilChanged } from 'rxjs';

import { TicketService } from '../../../core/services/ticket.service';
import { AuthService } from '../../../core/services/auth.service';
import { TICKET_PRIORITIES, TICKET_STATUSES, TicketListItem, TicketPriority, TicketStatus } from '../../../core/models';
import { StatusChipComponent } from '../../../shared/components/status-chip/status-chip.component';

@Component({
  selector: 'app-ticket-list',
  standalone: true,
  imports: [
    CommonModule,
    ReactiveFormsModule,
    RouterLink,
    MatTableModule,
    MatPaginatorModule,
    MatSortModule,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatButtonModule,
    MatIconModule,
    MatProgressBarModule,
    StatusChipComponent
  ],
  templateUrl: './ticket-list.component.html',
  styleUrl: './ticket-list.component.scss'
})
export class TicketListComponent implements OnInit {
  private ticketService = inject(TicketService);
  private fb = inject(FormBuilder);
  private router = inject(Router);
  authService = inject(AuthService);

  @ViewChild(MatPaginator) paginator!: MatPaginator;
  @ViewChild(MatSort) sort!: MatSort;

  readonly statuses = TICKET_STATUSES;
  readonly priorities = TICKET_PRIORITIES;
  readonly displayedColumns = ['id', 'title', 'status', 'priority', 'createdByName', 'assignedAgentName', 'updatedAtUtc'];

  loading = false;
  totalCount = 0;
  pageSize = 10;
  tickets: TicketListItem[] = [];

  filterForm = this.fb.nonNullable.group({
    searchTerm: [''],
    status: [''],
    priority: ['']
  });

  private currentSort: Sort = { active: 'createdAtUtc', direction: 'desc' };
  private currentPage = 0;

  ngOnInit(): void {
    this.load();

    this.filterForm.valueChanges.pipe(debounceTime(350), distinctUntilChanged()).subscribe(() => {
      this.currentPage = 0;
      this.load();
    });
  }

  onSortChange(sort: Sort): void {
    this.currentSort = sort;
    this.load();
  }

  onPageChange(event: PageEvent): void {
    this.currentPage = event.pageIndex;
    this.pageSize = event.pageSize;
    this.load();
  }

  openTicket(id: number): void {
    this.router.navigate(['/tickets', id]);
  }

  private load(): void {
    this.loading = true;
    const { searchTerm, status, priority } = this.filterForm.getRawValue();

    this.ticketService
      .search({
        searchTerm: searchTerm || undefined,
        status: (status || undefined) as TicketStatus | undefined,
        priority: (priority || undefined) as TicketPriority | undefined,
        sortBy: this.currentSort.active || 'createdAtUtc',
        sortDescending: this.currentSort.direction !== 'asc',
        pageNumber: this.currentPage + 1,
        pageSize: this.pageSize
      })
      .subscribe({
        next: (result) => {
          this.tickets = result.items;
          this.totalCount = result.totalCount;
          this.loading = false;
        },
        error: () => (this.loading = false)
      });
  }
}
