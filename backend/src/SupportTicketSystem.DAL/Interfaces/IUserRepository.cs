using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.DAL.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct = default);
    Task<List<User>> GetByRoleAsync(UserRole role, CancellationToken ct = default);
    Task<List<User>> GetAllAsync(CancellationToken ct = default);
}
