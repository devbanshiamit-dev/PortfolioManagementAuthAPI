using PortfolioManagementAuthAPI.Models;

namespace PortfolioManagementAuthAPI.DTO
{
    public class RefreshTokenDTO
    {
        public Guid SessionId { get; set; }
        public required User user { get; set; }
    }
}