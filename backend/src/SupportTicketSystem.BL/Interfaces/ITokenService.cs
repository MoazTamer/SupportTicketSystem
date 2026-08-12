using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.BL.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAtUtc) GenerateAccessToken(User user);

    string GenerateRefreshTokenValue();
}
