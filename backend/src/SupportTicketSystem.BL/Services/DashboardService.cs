using SupportTicketSystem.BL.DTOs.Dashboard;
using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.DAL.Interfaces;

namespace SupportTicketSystem.BL.Services;

public class DashboardService : IDashboardService
{
    private const int TrendDays = 14;
    private readonly IUnitOfWork _uow;

    public DashboardService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default)
    {
        var statusCounts = await _uow.Dashboard.GetStatusCountsAsync(ct);
        var openCritical = await _uow.Dashboard.GetOpenCriticalCountAsync(ct);
        var avgResolutionHours = await _uow.Dashboard.GetAverageResolutionHoursAsync(ct);
        var workload = await _uow.Dashboard.GetAgentWorkloadAsync(ct);
        var trend = await _uow.Dashboard.GetTicketsCreatedPerDayAsync(TrendDays, ct);

        var countsByStatus = Enum.GetValues<TicketStatus>()
            .ToDictionary(s => s.ToString(), s => statusCounts.FirstOrDefault(c => c.Status == s)?.Count ?? 0);

        return new DashboardSummaryDto
        {
            TotalTickets = countsByStatus.Values.Sum(),
            CountsByStatus = countsByStatus,
            OpenCriticalCount = openCritical,
            AverageResolutionHours = avgResolutionHours,
            AgentWorkload = workload.Select(w => new AgentWorkloadDto
            {
                AgentId = w.AgentId,
                AgentName = w.AgentName,
                OpenCount = w.OpenCount,
                InProgressCount = w.InProgressCount
            }).ToList(),
            TicketsCreatedTrend = trend.Select(t => new DailyCountDto { Date = t.Date, Count = t.Count }).ToList()
        };
    }
}
