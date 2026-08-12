using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.Common.Enums;

namespace SupportTicketSystem.UnitTests.TestHelpers;

public class FakeCurrentUserService : ICurrentUserService
{
    public int UserId { get; set; }
    public UserRole Role { get; set; }

    public FakeCurrentUserService(int userId, UserRole role)
    {
        UserId = userId;
        Role = role;
    }
}
