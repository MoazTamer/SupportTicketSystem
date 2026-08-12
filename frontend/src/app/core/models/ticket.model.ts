import { TicketPriority, TicketStatus } from './user.model';

export interface TicketListItem {
  id: number;
  title: string;
  status: TicketStatus;
  priority: TicketPriority;
  createdByName: string;
  assignedAgentName: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
}

export interface Comment {
  id: number;
  authorName: string;
  authorRole: string;
  content: string;
  createdAtUtc: string;
}

export interface TimeEntry {
  id: number;
  agentName: string;
  workDate: string;
  durationMinutes: number;
  description: string | null;
  createdAtUtc: string;
}

export interface TimelineEntry {
  type: 'Created' | 'StatusChanged' | 'PriorityChanged' | 'AssigneeChanged' | 'CommentAdded' | 'TimeLogged';
  actorName: string;
  oldValue: string | null;
  newValue: string | null;
  text: string | null;
  createdAtUtc: string;
}

export interface TicketDetail {
  id: number;
  title: string;
  description: string;
  status: TicketStatus;
  priority: TicketPriority;
  createdByUserId: number;
  createdByName: string;
  assignedAgentId: number | null;
  assignedAgentName: string | null;
  createdAtUtc: string;
  updatedAtUtc: string;
  resolvedAtUtc: string | null;
  closedAtUtc: string | null;
  rowVersion: string;
  comments: Comment[];
  timeline: TimelineEntry[];
  timeEntries: TimeEntry[];
  totalTimeSpentMinutes: number;
}

export interface CreateTicketRequest {
  title: string;
  description: string;
  priority: TicketPriority;
}

export interface UpdateTicketStatusRequest {
  status: TicketStatus;
  rowVersion: string;
}

export interface UpdateTicketPriorityRequest {
  priority: TicketPriority;
  rowVersion: string;
}

export interface AssignTicketRequest {
  agentUserId: number;
  rowVersion: string;
}

export interface TicketQuery {
  searchTerm?: string;
  status?: TicketStatus;
  priority?: TicketPriority;
  sortBy?: string;
  sortDescending?: boolean;
  pageNumber?: number;
  pageSize?: number;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  pageNumber: number;
  pageSize: number;
  totalPages: number;
}
