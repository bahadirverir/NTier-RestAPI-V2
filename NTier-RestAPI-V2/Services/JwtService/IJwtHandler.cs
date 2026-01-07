using System.Security.Claims;
using Entities.Models;

namespace Services.JwtService
{ 
    public interface IJwtHandlerService
    {
        string CreateToken(AppUser user, IList<string> roles);
        RefreshToken GenerateRefreshToken(string userId);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
    }
}
