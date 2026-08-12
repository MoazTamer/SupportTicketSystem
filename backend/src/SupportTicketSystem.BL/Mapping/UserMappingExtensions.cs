using SupportTicketSystem.BL.DTOs.Auth;
using SupportTicketSystem.BL.DTOs.Users;
using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.BL.Mapping;

public static class UserMappingExtensions
{
    public static UserDto ToDto(this User u) => new()
    {
        Id = u.Id,
        FirstName = u.FirstName,
        LastName = u.LastName,
        Email = u.Email,
        Role = u.Role.ToString(),
        IsActive = u.IsActive,
        CreatedAtUtc = u.CreatedAtUtc
    };

    public static UserProfileDto ToProfileDto(this User u) => new()
    {
        Id = u.Id,
        FirstName = u.FirstName,
        LastName = u.LastName,
        Email = u.Email,
        Role = u.Role.ToString()
    };
}
