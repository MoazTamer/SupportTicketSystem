using SupportTicketSystem.BL.DTOs.Dashboard;

namespace SupportTicketSystem.BL.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetSummaryAsync(CancellationToken ct = default);
}
