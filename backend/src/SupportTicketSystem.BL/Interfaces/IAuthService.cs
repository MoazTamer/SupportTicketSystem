using SupportTicketSystem.BL.DTOs.Auth;

namespace SupportTicketSystem.BL.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken ct = default);

    Task<AuthResponseDto> RefreshAsync(string refreshTokenValue, CancellationToken ct = default);

    Task LogoutAsync(string refreshTokenValue, CancellationToken ct = default);
}
