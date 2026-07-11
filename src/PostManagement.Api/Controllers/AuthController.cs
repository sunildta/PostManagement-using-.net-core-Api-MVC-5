using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PostManagement.Application.DTOs.Auth;
using PostManagement.Application.DTOs.Common;
using PostManagement.Application.Interfaces.Services;

namespace PostManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IValidator<RegisterRequestDto> _registerValidator;
    private readonly IValidator<LoginRequestDto> _loginValidator;

    public AuthController(
        IAuthService authService,
        IValidator<RegisterRequestDto> registerValidator,
        IValidator<LoginRequestDto> loginValidator)
    {
        _authService = authService;
        _registerValidator = registerValidator;
        _loginValidator = loginValidator;
    }

    /// <summary>Creates a new user account and immediately logs them in (returns tokens).</summary>
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterRequestDto request)
    {
        var validationResult = await _registerValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return BadRequest(ApiResponse<object>.FailureResponse(
                string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage))));

        var result = await _authService.RegisterAsync(request);
        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Registration Successful."));
    }

    /// <summary>Validates credentials and returns a fresh access token + refresh token pair.</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginRequestDto request)
    {
        var validationResult = await _loginValidator.ValidateAsync(request);
        if (!validationResult.IsValid)
            return BadRequest(ApiResponse<object>.FailureResponse(
                string.Join(" | ", validationResult.Errors.Select(e => e.ErrorMessage))));

        var result = await _authService.LoginAsync(request);
        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Login successful."));
    }
    /// <summary>
    /// Exchanges a still-valid refresh token for a brand new access token + refresh token pair.
    /// This is what the MVC frontend calls silently when the access token has expired.
    /// </summary>
    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> RefreshToken([FromBody] RefreshTokenRequestDto request)
    {
        var result = await _authService.RefreshTokenAsync(request);
        return Ok(ApiResponse<AuthResponseDto>.SuccessResponse(result, "Token refreshed successfully."));
    }

    /// <summary>Revokes the given refresh token so it can no longer be used to mint new access tokens.</summary>
    [Authorize]
    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<object>>> Logout([FromBody] LogoutRequestDto request)
    {
        await _authService.LogoutAsync(request);
        return Ok(ApiResponse<object>.SuccessResponse(new { }, "Logged out successfully."));
    }
}