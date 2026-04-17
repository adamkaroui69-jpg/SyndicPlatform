using System.Security.Claims;
using Syndic.Domain.Entities;

namespace Syndic.Domain.Interfaces;

public interface IAuthService
{
    void CreatePasswordHash(string password, out string passwordHash, out byte[] passwordSalt);
    bool VerifyPasswordHash(string password, string storedHash, byte[] storedSalt);
    string CreateToken(ApplicationUser user);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
