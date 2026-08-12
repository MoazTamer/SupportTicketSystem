namespace SupportTicketSystem.BL.DTOs.Dashboard;

public class DashboardSummaryDto
{
    public int TotalTickets { get; set; }
    public Dictionary<string, int> CountsByStatus { get; set; } = new();
    public int OpenCriticalCount { get; set; }
    public double? AverageResolutionHours { get; set; }
    public List<AgentWorkloadDto> AgentWorkload { get; set; } = new();

    public List<DailyCountDto> TicketsCreatedTrend { get; set; } = new();
}

public class AgentWorkloadDto
{
    public int AgentId { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public int OpenCount { get; set; }
    public int InProgressCount { get; set; }
    public int TotalActiveCount => OpenCount + InProgressCount;
}

public class DailyCountDto
{
    public DateOnly Date { get; set; }
    public int Count { get; set; }
}
