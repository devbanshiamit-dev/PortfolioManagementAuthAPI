using PortfolioManagementAuthAPI.Models;

namespace PortfolioManagementAuthAPI.CompanyRepo
{
    public interface IReposetory
    {
        Task<Company> GetCompanyByIdAsync(int id);
        Task AddCompanyAsync(Company company);
        Task DeleteCompanyAync(int id);
        Task UpdateCompanyAsync(Company company);
    }
}