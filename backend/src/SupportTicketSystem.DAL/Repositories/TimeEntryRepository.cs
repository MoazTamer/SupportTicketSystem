using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.DAL.Data;
using SupportTicketSystem.DAL.Entities;
using SupportTicketSystem.DAL.Interfaces;

namespace SupportTicketSystem.DAL.Repositories;

public class TimeEntryRepository : GenericRepository<TimeEntry>, ITimeEntryRepository
{
    public TimeEntryRepository(AppDbContext context) : base(context) { }

    public async Task<List<TimeEntry>> GetByTicketIdAsync(int ticketId, CancellationToken ct = default)
        => await DbSet.AsNoTracking()
            .Include(te => te.AgentUser)
            .Where(te => te.TicketId == ticketId)
            .OrderByDescending(te => te.WorkDate)
            .ToListAsync(ct);

    public async Task<int> GetTotalMinutesForTicketAsync(int ticketId, CancellationToken ct = default)
        => await DbSet.Where(te => te.TicketId == ticketId).SumAsync(te => (int?)te.DurationMinutes, ct) ?? 0;
}
