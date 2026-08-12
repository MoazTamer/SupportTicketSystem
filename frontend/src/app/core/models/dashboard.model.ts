export interface AgentWorkload {
  agentId: number;
  agentName: string;
  openCount: number;
  inProgressCount: number;
  totalActiveCount: number;
}

export interface DailyCount {
  date: string;
  count: number;
}

export interface DashboardSummary {
  totalTickets: number;
  countsByStatus: Record<string, number>;
  openCriticalCount: number;
  averageResolutionHours: number | null;
  agentWorkload: AgentWorkload[];
  ticketsCreatedTrend: DailyCount[];
}
