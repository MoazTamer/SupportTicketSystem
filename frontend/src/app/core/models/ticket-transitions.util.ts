import { TicketStatus, UserRole } from '../models';

const GENERAL_GRAPH: Record<TicketStatus, TicketStatus[]> = {
  Open: ['InProgress'],
  InProgress: ['Open', 'Resolved'],
  Resolved: ['InProgress', 'Closed'],
  Closed: ['Open']
};

export function getAvailableStatusTransitions(role: UserRole, current: TicketStatus): TicketStatus[] {
  const general = GENERAL_GRAPH[current] ?? [];

  switch (role) {
    case 'Admin':
      return general;
    case 'SupportAgent':
      return current === 'Closed' ? [] : general;
    case 'Customer':
      return current === 'Resolved' ? ['Closed'] : [];
    default:
      return [];
  }
}
