using PortfolioManagementAuthAPI.CompanyRepo;
using PortfolioManagementAuthAPI.DTO;
using PortfolioManagementAuthAPI.Exceptions;
using PortfolioManagementAuthAPI.Models;
using PortfolioManagementAuthAPI.PasswordSecurity;
using PortfolioManagementAuthAPI.Repo;
using PortfolioManagementAuthAPI.Services;

namespace PortfolioManagementAuthAPI.CompanyService
{
    public class Services : IServices
    {
        private readonly IRepository Companyrepo;
        private readonly IJwtMethods jwt;
        private readonly IUserRepository userepo;
        public Services (IRepository repo, IJwtMethods jwt, IUserRepository user)
        {
            this.Companyrepo = repo;
            this.jwt = jwt;
            this.userepo = user;
        }

        public async Task<ResponseDTO> RegisterCompanyAsync(RegisterCompanyDTO dto)
        {
            // Validate Company
            await ValidateRequest(dto.CompanyName, dto.CompanyEmail, dto.CompanyPhoneNumber, null);

            // Create Company
            var company = new Company
            {
                CompanyName = dto.CompanyName,
                Email = dto.CompanyEmail,
                PhoneNumber = dto.CompanyPhoneNumber
            };

            await Companyrepo.AddCompanyAsync(company);

            // Validate Owner
            await ValidateRequest(
                dto.OwnerName,
                dto.OwnerEmail,
                dto.OwnerPhoneNumber,
                dto.Password);

            // Create Owner User
            var newUser = new User
            {
                UserName = dto.OwnerName,
                Email = dto.OwnerEmail,
                PhoneNumber = dto.OwnerPhoneNumber,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                Role = Role.Owner,
                CompanyId = company.Id,
                Company = company
            };

            await userepo.AddUserAsync(newUser);

            // Generate Refresh Token
            var refreshToken = jwt.GenerateRefreshToken(newUser);

            newUser.RefreshTokens.Add(refreshToken);

            // Save Refresh Token
            await userepo.AddRefreshTokenAsync(refreshToken);

            // Generate Access Token
            var accessToken = jwt.GenerateAccessToken(newUser);

            return new ResponseDTO
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token
            };
        }
        public async Task<ResponseDTO> LoginAsync(LoginDTO Dto)
        {
            var ExistingUser = await userepo.GetUserByEmailAsync(Dto.Email);

            if (ExistingUser == null)
            {
                throw new InvalidCredentialsException("Invalid Email Or Password");
            }

            if (!PasswordHasher.VerifyPassword(ExistingUser.PasswordHash, Dto.Password))
            {
                throw new InvalidCredentialsException("Invalid Password");
            }

            return await GetAllTokensAsync(ExistingUser);
        }

        private async Task ValidateRequest(string name, string email, string phoneNumber, string? password = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException(nameof(name));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentNullException(nameof(email));

            if (password == null)
            {
                var company = await Companyrepo.GetCompanyByEmailAsync(email);
                if (company != null)
                {
                    throw new EmailAlreadyExistsException(
                        "Email Already Exist, Go for Login");
                }
            }
            else
            {
                var duser = await userepo.GetUserByEmailAsync(email);
                if (duser != null)
                {
                    throw new EmailAlreadyExistsException(
                        "User Already Exist, Go for Login");
                }

                if (string.IsNullOrWhiteSpace(password))
                    throw new ArgumentNullException(nameof(password));
            }

            if (string.IsNullOrWhiteSpace(phoneNumber))
                throw new ArgumentNullException(nameof(phoneNumber));
        }

        private async Task<ResponseDTO> GetAllTokensAsync(User user)
        {
            var Access = jwt.GenerateAccessToken(user);
            var RF = jwt.GenerateRefreshToken(user);

            await userepo.AddRefreshTokenAsync(RF);

            return new ResponseDTO
            {
                AccessToken = Access,
                RefreshToken = RF.Token,
            };
        }
    }
}
