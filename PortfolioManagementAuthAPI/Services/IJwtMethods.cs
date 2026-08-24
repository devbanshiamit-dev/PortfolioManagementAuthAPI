using PortfolioManagementAuthAPI.DTO;
using PortfolioManagementAuthAPI.Models;
using System.Security.Claims;

namespace PortfolioManagementAuthAPI.Services
{
    public interface IJwtMethods
    {
        public string GenerateAccessToken(User user, Guid SessonId);
        public RefreshToken GenerateRefreshToken(RefreshTokenDTO tokenDTO);
        ClaimsPrincipal? ValidateToken(string token);
    }
}
