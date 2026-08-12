using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.Common.Constants;
using SupportTicketSystem.Common.Enums;

namespace SupportTicketSystem.API.Extensions;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public int UserId
    {
        get
        {
            var value = _httpContextAccessor.HttpContext?.User.FindFirst(CustomClaimTypes.UserId)?.Value;
            return int.TryParse(value, out var id) ? id : 0;
        }
    }

    public UserRole Role
    {
        get
        {
            var value = _httpContextAccessor.HttpContext?.User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value;
            return Enum.TryParse<UserRole>(value, out var role) ? role : throw new InvalidOperationException("No authenticated user role found on the current request.");
        }
    }
}
