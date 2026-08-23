using PortfolioManagementAuthAPI.DTO;

namespace PortfolioManagementAuthAPI.CompanyService
{
    public interface IServices
    {
        Task<ResponseDTO> RegisterCompanyAsync(RegisterCompanyDTO dto);
        Task<ResponseDTO> LoginAsync(LoginDTO Dto);
    }
}
