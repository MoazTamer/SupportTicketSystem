using SupportTicketSystem.DAL.Data;
using SupportTicketSystem.DAL.Entities;
using SupportTicketSystem.DAL.Interfaces;

namespace SupportTicketSystem.DAL.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    private ITicketRepository? _tickets;
    private IUserRepository? _users;
    private IGenericRepository<Comment>? _comments;
    private IGenericRepository<TicketActivity>? _ticketActivities;
    private ITimeEntryRepository? _timeEntries;
    private IRefreshTokenRepository? _refreshTokens;
    private IDashboardRepository? _dashboard;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
    }

    public ITicketRepository Tickets => _tickets ??= new TicketRepository(_context);
    public IUserRepository Users => _users ??= new UserRepository(_context);
    public IGenericRepository<Comment> Comments => _comments ??= new GenericRepository<Comment>(_context);
    public IGenericRepository<TicketActivity> TicketActivities => _ticketActivities ??= new GenericRepository<TicketActivity>(_context);
    public ITimeEntryRepository TimeEntries => _timeEntries ??= new TimeEntryRepository(_context);
    public IRefreshTokenRepository RefreshTokens => _refreshTokens ??= new RefreshTokenRepository(_context);
    public IDashboardRepository Dashboard => _dashboard ??= new DashboardRepository(_context);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
