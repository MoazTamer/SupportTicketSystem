using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.DAL.Interfaces;

public interface ITimeEntryRepository : IGenericRepository<TimeEntry>
{
    Task<List<TimeEntry>> GetByTicketIdAsync(int ticketId, CancellationToken ct = default);

    Task<int> GetTotalMinutesForTicketAsync(int ticketId, CancellationToken ct = default);
}
