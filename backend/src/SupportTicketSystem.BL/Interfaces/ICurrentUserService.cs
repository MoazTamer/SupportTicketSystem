using SupportTicketSystem.Common.Enums;

namespace SupportTicketSystem.BL.Interfaces;

public interface ICurrentUserService
{
    int UserId { get; }
    UserRole Role { get; }
}
