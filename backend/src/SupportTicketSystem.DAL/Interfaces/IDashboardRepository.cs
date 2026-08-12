using SupportTicketSystem.Common.Enums;

namespace SupportTicketSystem.DAL.Interfaces;

public record StatusCountResult(TicketStatus Status, int Count);
public record AgentWorkloadResult(int AgentId, string AgentName, int OpenCount, int InProgressCount);
public record DailyCountResult(DateOnly Date, int Count);

public interface IDashboardRepository
{
    Task<List<StatusCountResult>> GetStatusCountsAsync(CancellationToken ct = default);
    Task<int> GetOpenCriticalCountAsync(CancellationToken ct = default);

    Task<double?> GetAverageResolutionHoursAsync(CancellationToken ct = default);

    Task<List<AgentWorkloadResult>> GetAgentWorkloadAsync(CancellationToken ct = default);

    Task<List<DailyCountResult>> GetTicketsCreatedPerDayAsync(int days, CancellationToken ct = default);
}
