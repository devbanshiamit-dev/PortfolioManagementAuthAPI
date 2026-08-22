using PortfolioManagementAuthAPI.DTO;
using PortfolioManagementAuthAPI.Models;
using System.Security.Claims;

namespace PortfolioManagementAuthAPI.Services
{
    public interface IJwtMethods
    {
        public string GenerateAccessToken(User user);
        public UserRefreshToken GenerateRefreshToken(User user);
        ClaimsPrincipal? ValidateToken(string token);
    }
}
