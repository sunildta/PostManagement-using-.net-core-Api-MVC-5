using Microsoft.Extensions.Options;
using PostManagement.Application.Common;
using PostManagement.Application.DTOs.Auth;
using PostManagement.Application.Interfaces.Repositories;
using PostManagement.Application.Interfaces.Services;
using PostManagement.Domain.Entities;
using PostManagement.Application.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostManagement.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenService _tokenService;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITokenService tokenService,
        IOptions<JwtSettings> jwtSettings)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _tokenService = tokenService;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request)
    {
        if (request.Password != request.ConfirmPassword)
            throw new BadRequestException("Password and confirmation password do not match.");

        if (await _userRepository.UsernameExistsAsync(request.Username))
            throw new ConflictException($"Username '{request.Username}' is already taken.");

        if (await _userRepository.EmailExistsAsync(request.Email))
            throw new ConflictException($"Email '{request.Email}' is already registered.");

        var user = new User
        {
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = "User",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        user.Id = await _userRepository.CreateAsync(user);

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request)
    {
        var user = await _userRepository.GetByUsernameOrEmailAsync(request.UsernameOrEmail)
            ?? throw new UnauthorizedException("Invalid username/email or password.");

        if (!user.IsActive)
            throw new UnauthorizedException("This account has been deactivated.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedException("Invalid username/email or password.");

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request)
    {
        var existingToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        if (!existingToken.IsActive)
            throw new UnauthorizedException("Refresh token has expired or been revoked. Please log in again.");

        var user = await _userRepository.GetByIdAsync(existingToken.UserId)
            ?? throw new UnauthorizedException("User associated with this token no longer exists.");

        // Rotation: the old refresh token is revoked and immediately replaced by a new one.
        // This limits the damage if a refresh token is ever stolen - it can only be used once.
        var newRefreshTokenValue = _tokenService.GenerateRefreshToken();

        existingToken.RevokedAt = DateTime.UtcNow;
        existingToken.ReplacedByToken = newRefreshTokenValue;
        await _refreshTokenRepository.UpdateAsync(existingToken);

        var newRefreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = newRefreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            CreatedAt = DateTime.UtcNow
        };
        newRefreshToken.Id = await _refreshTokenRepository.CreateAsync(newRefreshToken);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            AccessToken = _tokenService.GenerateAccessToken(user),
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            RefreshToken = newRefreshToken.Token,
            RefreshTokenExpiresAt = newRefreshToken.ExpiresAt
        };
    }

    public async Task LogoutAsync(LogoutRequestDto request)
    {
        var existingToken = await _refreshTokenRepository.GetByTokenAsync(request.RefreshToken);

        // Logout is idempotent: if the token is already gone/revoked there's nothing more to do.
        if (existingToken is null || !existingToken.IsActive)
            return;

        existingToken.RevokedAt = DateTime.UtcNow;
        await _refreshTokenRepository.UpdateAsync(existingToken);
    }

    private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
    {
        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshTokenValue = _tokenService.GenerateRefreshToken();

        var refreshToken = new RefreshToken
        {
            UserId = user.Id,
            Token = refreshTokenValue,
            ExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            CreatedAt = DateTime.UtcNow
        };
        refreshToken.Id = await _refreshTokenRepository.CreateAsync(refreshToken);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            AccessToken = accessToken,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            RefreshToken = refreshToken.Token,
            RefreshTokenExpiresAt = refreshToken.ExpiresAt
        };
    }
}
