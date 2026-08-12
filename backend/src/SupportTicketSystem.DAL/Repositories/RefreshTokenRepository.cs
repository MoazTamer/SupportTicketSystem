using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.DAL.Data;
using SupportTicketSystem.DAL.Entities;
using SupportTicketSystem.DAL.Interfaces;

namespace SupportTicketSystem.DAL.Repositories;

public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
{
    public RefreshTokenRepository(AppDbContext context) : base(context) { }

    public async Task<RefreshToken?> GetByTokenAsync(string token, CancellationToken ct = default)
        => await DbSet.Include(r => r.User).FirstOrDefaultAsync(r => r.Token == token, ct);
}
