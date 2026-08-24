using PortfolioManagementAuthAPI.DTO;
using PortfolioManagementAuthAPI.Models;

namespace PortfolioManagementAuthAPI.CompanyService
{
    public interface IServices
    {
        Task<ResponseDTO> RegisterCompanyAsync(RegisterCompanyDTO dto);
        Task<ResponseDTO> LoginAsync(LoginDTO Dto);
        Task<ResponseDTO> GetAccessTokenAsync(int Userid, Guid SessonId);
        Task<ResponseDTO> RotateRefreshTokenAsync(int userId, Guid sessionId,
            string refreshTokenValue);
        Task<bool> LogOutAsync(string RefreshToken);
        Task LogOutFromAllAsync(int Id);
        Task RemoveAsync(int id);
        Task AssignRoleAsync(int ownerId, int userId, Role role);
    }
}
