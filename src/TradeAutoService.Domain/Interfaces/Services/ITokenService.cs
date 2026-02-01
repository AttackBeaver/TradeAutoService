using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;
using TradeAutoService.Domain.Entities.User;

namespace TradeAutoService.Domain.Interfaces.Services
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        string GenerateRefreshToken();
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
        bool ValidateToken(string token);
        string GetUserIdFromToken(string token);
        IEnumerable<Claim> GetClaims(User user);
    }
}
