using SupportTicketSystem.BL.DTOs.Auth;
using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.BL.Mapping;
using SupportTicketSystem.BL.Settings;
using SupportTicketSystem.Common.Exceptions;
using SupportTicketSystem.DAL.Entities;
using SupportTicketSystem.DAL.Interfaces;
using Microsoft.Extensions.Options;

namespace SupportTicketSystem.BL.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _uow;
    private readonly ITokenService _tokenService;
    private readonly JwtSettings _jwtSettings;

    public AuthService(IUnitOfWork uow, ITokenService tokenService, IOptions<JwtSettings> jwtSettings)
    {
        _uow = uow;
        _tokenService = tokenService;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken ct = default)
    {
        var user = await _uow.Users.GetByEmailAsync(request.Email, ct);

        if (user is null || !user.IsActive || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            throw new InvalidCredentialsException();
        }

        return await IssueTokensAsync(user, ct);
    }

    public async Task<AuthResponseDto> RefreshAsync(string refreshTokenValue, CancellationToken ct = default)
    {
        var existingToken = await _uow.RefreshTokens.GetByTokenAsync(refreshTokenValue, ct);

        if (existingToken is null)
        {
            throw new InvalidCredentialsException();
        }

        if (existingToken.RevokedAtUtc is not null)
        {
            var userTokens = existingToken.User.RefreshTokens.Where(t => t.IsActive);
            foreach (var t in userTokens)
            {
                t.RevokedAtUtc = DateTime.UtcNow;
            }
            await _uow.SaveChangesAsync(ct);
            throw new InvalidCredentialsException();
        }

        if (!existingToken.IsActive)
        {
            throw new InvalidCredentialsException(); // expired
        }

        var user = existingToken.User;
        if (!user.IsActive)
        {
            throw new InvalidCredentialsException();
        }

        var (accessToken, accessExpiresAtUtc) = _tokenService.GenerateAccessToken(user);
        var newRefreshValue = _tokenService.GenerateRefreshTokenValue();

        existingToken.RevokedAtUtc = DateTime.UtcNow;
        existingToken.ReplacedByToken = newRefreshValue;

        var newRefreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = newRefreshValue,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
        };

        await _uow.RefreshTokens.AddAsync(newRefreshToken, ct);
        await _uow.SaveChangesAsync(ct);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = accessExpiresAtUtc,
            RefreshToken = newRefreshValue,
            User = user.ToProfileDto()
        };
    }

    public async Task LogoutAsync(string refreshTokenValue, CancellationToken ct = default)
    {
        var token = await _uow.RefreshTokens.GetByTokenAsync(refreshTokenValue, ct);
        if (token is null || token.RevokedAtUtc is not null) return; 

        token.RevokedAtUtc = DateTime.UtcNow;
        await _uow.SaveChangesAsync(ct);
    }

    private async Task<AuthResponseDto> IssueTokensAsync(User user, CancellationToken ct)
    {
        var (accessToken, accessExpiresAtUtc) = _tokenService.GenerateAccessToken(user);
        var refreshValue = _tokenService.GenerateRefreshTokenValue();

        await _uow.RefreshTokens.AddAsync(new RefreshToken
        {
            UserId = user.Id,
            Token = refreshValue,
            CreatedAtUtc = DateTime.UtcNow,
            ExpiresAtUtc = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryDays)
        }, ct);

        await _uow.SaveChangesAsync(ct);

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            AccessTokenExpiresAtUtc = accessExpiresAtUtc,
            RefreshToken = refreshValue,
            User = user.ToProfileDto()
        };
    }
}
