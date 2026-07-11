using PostManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace PostManagement.Application.Interfaces.Services;

public interface ITokenService
{
    /// <summary>Generates a short-lived signed JWT containing the user's id, username, email and role.</summary>
    string GenerateAccessToken(User user);

    /// <summary>Generates a cryptographically random opaque string used as the refresh token value.</summary>
    string GenerateRefreshToken();

    /// <summary>Reads the claims out of an access token even if it has already expired (signature is still validated).</summary>
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}