using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.DAL.Data;
using SupportTicketSystem.DAL.Entities;
using SupportTicketSystem.DAL.Interfaces;

namespace SupportTicketSystem.DAL.Repositories;

public class UserRepository : GenericRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context) { }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken ct = default)
        => await DbSet.FirstOrDefaultAsync(u => u.Email == email, ct);

    public async Task<List<User>> GetByRoleAsync(UserRole role, CancellationToken ct = default)
        => await DbSet.AsNoTracking().Where(u => u.Role == role && u.IsActive).ToListAsync(ct);

    public async Task<List<User>> GetAllAsync(CancellationToken ct = default)
        => await DbSet.AsNoTracking().OrderBy(u => u.LastName).ThenBy(u => u.FirstName).ToListAsync(ct);
}
