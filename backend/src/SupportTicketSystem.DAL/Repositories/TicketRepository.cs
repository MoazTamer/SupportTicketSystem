using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.DAL.Data;
using SupportTicketSystem.DAL.Entities;
using SupportTicketSystem.DAL.Interfaces;

namespace SupportTicketSystem.DAL.Repositories;

public class TicketRepository : GenericRepository<Ticket>, ITicketRepository
{
    public TicketRepository(AppDbContext context) : base(context) { }

    public async Task<PagedResult<Ticket>> SearchAsync(TicketQueryParameters p, CancellationToken ct = default)
    {
        var query = DbSet.AsNoTracking()
            .Include(t => t.CreatedByUser)
            .Include(t => t.AssignedAgent)
            .AsQueryable();

        if (p.CreatedByUserId.HasValue)
            query = query.Where(t => t.CreatedByUserId == p.CreatedByUserId.Value);

        if (p.AssignedAgentId.HasValue)
            query = query.Where(t => t.AssignedAgentId == p.AssignedAgentId.Value);

        if (p.Status.HasValue)
            query = query.Where(t => t.Status == p.Status.Value);

        if (p.Priority.HasValue)
            query = query.Where(t => t.Priority == p.Priority.Value);

        if (!string.IsNullOrWhiteSpace(p.SearchTerm))
        {
            var pattern = $"%{p.SearchTerm.Trim()}%";
            query = query.Where(t => EF.Functions.Like(t.Title, pattern) || EF.Functions.Like(t.Description, pattern));
        }

        var totalCount = await query.CountAsync(ct);

        query = (p.SortBy, p.SortDescending) switch
        {
            ("Title", false) => query.OrderBy(t => t.Title),
            ("Title", true) => query.OrderByDescending(t => t.Title),
            ("Priority", false) => query.OrderBy(t => t.Priority),
            ("Priority", true) => query.OrderByDescending(t => t.Priority),
            ("Status", false) => query.OrderBy(t => t.Status),
            ("Status", true) => query.OrderByDescending(t => t.Status),
            ("UpdatedAtUtc", false) => query.OrderBy(t => t.UpdatedAtUtc),
            ("UpdatedAtUtc", true) => query.OrderByDescending(t => t.UpdatedAtUtc),
            (_, false) => query.OrderBy(t => t.CreatedAtUtc),
            (_, true) => query.OrderByDescending(t => t.CreatedAtUtc),
        };

        var pageSize = p.PageSize <= 0 ? 10 : p.PageSize;
        var pageNumber = p.PageNumber <= 0 ? 1 : p.PageNumber;

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedResult<Ticket>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<Ticket?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default)
    {
        return await DbSet
            .Include(t => t.CreatedByUser)
            .Include(t => t.AssignedAgent)
            .Include(t => t.Comments).ThenInclude(c => c.AuthorUser)
            .Include(t => t.Activities).ThenInclude(a => a.ActorUser)
            .Include(t => t.TimeEntries).ThenInclude(te => te.AgentUser)
            .FirstOrDefaultAsync(t => t.Id == id, ct);
    }

    public void SetOriginalRowVersion(Ticket ticket, byte[] rowVersion)
    {
        Context.Entry(ticket).Property(t => t.RowVersion).OriginalValue = rowVersion;
    }
}
