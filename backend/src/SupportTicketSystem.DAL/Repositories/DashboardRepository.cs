using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.DAL.Data;
using SupportTicketSystem.DAL.Interfaces;

namespace SupportTicketSystem.DAL.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly AppDbContext _context;

    public DashboardRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StatusCountResult>> GetStatusCountsAsync(CancellationToken ct = default)
    {
        return await _context.Tickets
            .AsNoTracking()
            .GroupBy(t => t.Status)
            .Select(g => new StatusCountResult(g.Key, g.Count()))
            .ToListAsync(ct);
    }

    public async Task<int> GetOpenCriticalCountAsync(CancellationToken ct = default)
    {
        return await _context.Tickets
            .AsNoTracking()
            .CountAsync(t => t.Priority == TicketPriority.Critical &&
                              (t.Status == TicketStatus.Open || t.Status == TicketStatus.InProgress), ct);
    }

    public async Task<double?> GetAverageResolutionHoursAsync(CancellationToken ct = default)
    {
        var resolvedTickets = await _context.Tickets
            .AsNoTracking()
            .Where(t => t.ResolvedAtUtc != null)
            .Select(t => new { t.CreatedAtUtc, ResolvedAtUtc = t.ResolvedAtUtc!.Value })
            .ToListAsync(ct);

        if (resolvedTickets.Count == 0) return null;

        return resolvedTickets.Average(t => (t.ResolvedAtUtc - t.CreatedAtUtc).TotalHours);
    }

    public async Task<List<AgentWorkloadResult>> GetAgentWorkloadAsync(CancellationToken ct = default)
    {
        return await _context.Users
            .AsNoTracking()
            .Where(u => u.Role == UserRole.SupportAgent && u.IsActive)
            .Select(agent => new AgentWorkloadResult(
                agent.Id,
                agent.FirstName + " " + agent.LastName,
                agent.AssignedTickets.Count(t => t.Status == TicketStatus.Open),
                agent.AssignedTickets.Count(t => t.Status == TicketStatus.InProgress)))
            .ToListAsync(ct);
    }

    public async Task<List<DailyCountResult>> GetTicketsCreatedPerDayAsync(int days, CancellationToken ct = default)
    {
        var since = DateTime.UtcNow.Date.AddDays(-(days - 1));

        var raw = await _context.Tickets
            .AsNoTracking()
            .Where(t => t.CreatedAtUtc >= since)
            .GroupBy(t => t.CreatedAtUtc.Date)
            .Select(g => new { Date = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var result = new List<DailyCountResult>();
        for (var d = since; d <= DateTime.UtcNow.Date; d = d.AddDays(1))
        {
            var match = raw.FirstOrDefault(r => r.Date == d);
            result.Add(new DailyCountResult(DateOnly.FromDateTime(d), match?.Count ?? 0));
        }

        return result;
    }
}
