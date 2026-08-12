using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.DAL.Interfaces;

public interface IRefreshTokenRepository : IGenericRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default);
}
