using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.DAL.Interfaces;

public interface ITicketRepository : IGenericRepository<Ticket>
{
    Task<PagedResult<Ticket>> SearchAsync(TicketQueryParameters parameters, CancellationToken ct = default);

    Task<Ticket?> GetByIdWithDetailsAsync(int id, CancellationToken ct = default);

    void SetOriginalRowVersion(Ticket ticket, byte[] rowVersion);
}
