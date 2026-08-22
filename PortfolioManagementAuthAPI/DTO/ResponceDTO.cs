using PortfolioManagementAuthAPI.Models;

namespace PortfolioManagementAuthAPI.DTO
{
    public class ResponseDTO
    {
        public string AccessToken { get; set; } = string.Empty;
        public string RefreshToken { get; set; } = string.Empty;
    }
}
