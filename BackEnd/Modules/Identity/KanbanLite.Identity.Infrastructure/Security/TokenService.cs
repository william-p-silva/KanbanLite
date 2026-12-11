

using KanbanLite.Identity.Application.Interfaces.Security;
using KanbanLite.Identity.Domain.Entity;
using KanbanLite.Identity.Infrastructure.Settings;
using KanbanLite.SharedKernel.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Runtime;
using System.Security.Claims;
using System.Text;

namespace KanbanLite.Identity.Infrastructure.Security;

public class TokenService(
    IOptions<JwtSettings> settings) : ITokenService
{
    private readonly JwtSettings _settings = settings.Value;

    public string GenerateToken(User user)
    {
        if (string.IsNullOrWhiteSpace(_settings.Key))
            throw new InvalidStateException(
                "JWT secret key is not configured.");

        var keyBytes = Encoding.UTF8.GetBytes(_settings.Key);

        if (keyBytes.Length < 32)
            throw new InvalidStateException(
                "JWT secret key must contain at least 32 bytes.");

        var key = new SymmetricSecurityKey(keyBytes);

        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name.ToString()),
            new(ClaimTypes.Email, user.Email.ToString()),
            new(ClaimTypes.Role, user.SystemRole.ToString())
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(_settings.ExpirationHours),
            SigningCredentials = credentials,
            Issuer = _settings.Issuer,
            Audience = _settings.Audience
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }
}
