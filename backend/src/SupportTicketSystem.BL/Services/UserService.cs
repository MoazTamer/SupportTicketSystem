using SupportTicketSystem.BL.DTOs.Users;
using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.BL.Mapping;
using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.Common.Exceptions;
using SupportTicketSystem.DAL.Entities;
using SupportTicketSystem.DAL.Interfaces;

namespace SupportTicketSystem.BL.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _uow;

    public UserService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<List<UserDto>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await _uow.Users.GetAllAsync(ct);
        return users.Select(u => u.ToDto()).ToList();
    }

    public async Task<List<UserDto>> GetAgentsAsync(CancellationToken ct = default)
    {
        var agents = await _uow.Users.GetByRoleAsync(UserRole.SupportAgent, ct);
        return agents.Select(u => u.ToDto()).ToList();
    }

    public async Task<UserDto> CreateAsync(CreateUserRequestDto request, CancellationToken ct = default)
    {
        if (!Enum.TryParse<UserRole>(request.Role, ignoreCase: true, out var role))
        {
            throw new BusinessRuleException($"'{request.Role}' is not a valid role.");
        }

        var emailTaken = await _uow.Users.ExistsAsync(u => u.Email == request.Email, ct);
        if (emailTaken)
        {
            throw new ConflictException($"A user with email '{request.Email}' already exists.");
        }

        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = role,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        await _uow.Users.AddAsync(user, ct);
        await _uow.SaveChangesAsync(ct);

        return user.ToDto();
    }

    public async Task<UserDto> SetActiveStatusAsync(int userId, bool isActive, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByIdAsync(userId, ct)
            ?? throw new NotFoundException(nameof(User), userId);

        user.IsActive = isActive;
        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(ct);

        return user.ToDto();
    }
}
