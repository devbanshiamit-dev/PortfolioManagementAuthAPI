using PortfolioManagementAuthAPI.DTO;
using PortfolioManagementAuthAPI.Models;

namespace PortfolioManagementAuthAPI.Services
{
    public interface IUserService
    {
        Task<ResponseDTO> RegisterAsync(int companyId ,RequestDTO Dto);
        Task<ResponseDTO> LoginAsync(LoginDTO Dto);
        Task<bool> LogOutAsync(string RefreshToken);
        Task LogOutFromAllAsync(int Id);
        Task<ResponseDTO?> NewTokensAsync(string RefreshToken);
        Task ChangePasswordAsync(ChangePasswordDTO dto, int userId);
        Task RemoveAsync(int id);
    }
}