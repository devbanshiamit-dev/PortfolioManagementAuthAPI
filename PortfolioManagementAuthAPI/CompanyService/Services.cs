using PortfolioManagementAuthAPI.CompanyRepo;
using PortfolioManagementAuthAPI.DTO;
using PortfolioManagementAuthAPI.Models;

namespace PortfolioManagementAuthAPI.CompanyService
{
    public class Services
    {
        private readonly IReposetory repo;
        public Services (IReposetory repo) {  this.repo = repo; }

        
    }
}
