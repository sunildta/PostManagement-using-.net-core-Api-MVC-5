using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PostManagement.Application.DTOs.Auth;

/// <summary>
/// Returned by Register, Login, and RefreshToken. The MVC frontend stores AccessToken +
/// RefreshToken (e.g. in an encrypted cookie) and uses the two *ExpiresAt values to decide
/// when it needs to call /api/auth/refresh-token.
/// </summary>
public class AuthResponseDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;

    public string AccessToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAt { get; set; }

    public string RefreshToken { get; set; } = string.Empty;
    public DateTime RefreshTokenExpiresAt { get; set; }
}