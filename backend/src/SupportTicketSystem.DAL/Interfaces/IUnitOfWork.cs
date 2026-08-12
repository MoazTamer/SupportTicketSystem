using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.DAL.Interfaces;

public interface IUnitOfWork
{
    ITicketRepository Tickets { get; }
    IUserRepository Users { get; }
    IGenericRepository<Comment> Comments { get; }
    IGenericRepository<TicketActivity> TicketActivities { get; }
    ITimeEntryRepository TimeEntries { get; }
    IRefreshTokenRepository RefreshTokens { get; }
    IDashboardRepository Dashboard { get; }

    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
