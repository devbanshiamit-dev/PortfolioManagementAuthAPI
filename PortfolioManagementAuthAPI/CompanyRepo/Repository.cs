using Microsoft.EntityFrameworkCore;
using PortfolioManagementAuthAPI.Data;
using PortfolioManagementAuthAPI.Exceptions;
using PortfolioManagementAuthAPI.Models;

namespace PortfolioManagementAuthAPI.CompanyRepo
{
    public class Repository : IRepository
    {
        private readonly ApplicationDbContext _context;

        public Repository(ApplicationDbContext context) {  _context = context; }

        public async Task<Company> GetCompanyByIdAsync(int id)
        {
            var company = await _context.Companies.FirstOrDefaultAsync(x => x.Id == id);
            if (company == null) { throw new UserNotFoundException("Compnay Not Found"); }
            return company;
        }

        public async Task AddCompanyAsync(Company company)
        {
            await _context.Companies.AddAsync(company);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteCompanyAync(int id)
        {
            var company = await GetCompanyByIdAsync(id);
             _context.Companies.Remove(company);
        }
        public async Task UpdateCompanyAsync(Company company)
        {
            await _context.SaveChangesAsync();
        }

        public async Task<Company?> GetCompanyByEmailAsync(string email)
        {
            return await _context.Companies.FirstOrDefaultAsync(e => e.Email == email);
        }
    }
}
