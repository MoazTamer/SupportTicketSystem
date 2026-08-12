using SupportTicketSystem.BL.DTOs.Users;

namespace SupportTicketSystem.BL.Interfaces;
public interface IUserService
{
    Task<List<UserDto>> GetAllAsync(CancellationToken ct = default);
    Task<List<UserDto>> GetAgentsAsync(CancellationToken ct = default);
    Task<UserDto> CreateAsync(CreateUserRequestDto request, CancellationToken ct = default);
    Task<UserDto> SetActiveStatusAsync(int userId, bool isActive, CancellationToken ct = default);
}
