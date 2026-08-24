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

            var refreshToken = new RefreshTokenDTO 
            { 
                user = newUser, 
                SessionId = Guid.NewGuid()
            };

            // Generate Refresh Token
            return await GetAllTokensAsync(refreshToken);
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

            var refreshToken = new RefreshTokenDTO
            {
                user = ExistingUser,
                SessionId = Guid.NewGuid(),
            };
            return await GetAllTokensAsync(refreshToken);
        }
        public async Task<ResponseDTO> GetAccessTokenAsync(int Userid, Guid SessonId)
        {
            var refreshToken = await userepo.GetRefreshTokenBySessionIdAsync(SessonId);
            if (refreshToken == null) 
                throw new TokenNotFoundException("Token Not Found");

            if (refreshToken.UserId != Userid)
                throw new InvalidCredentialsException("User Not Matched");

            if (refreshToken.ExpiresAt <= DateTime.UtcNow)
                throw new TokenExpiredException(refreshToken.ExpiresAt.ToString());

            if(refreshToken.IsRevoked)
                throw new TokenRevokedException(refreshToken.IsRevoked.ToString());

            return new ResponseDTO
            {
                AccessToken = jwt.GenerateAccessToken(refreshToken.User!, refreshToken.SessionId),
                RefreshToken = refreshToken.Token
            };
        }
        public async Task<ResponseDTO> RotateRefreshTokenAsync(
    int userId,
    Guid sessionId,
    string refreshTokenValue)
        {
            // 1. Exact Refresh Token find karo
            var oldRefreshToken =
                await userepo.GetRefreshTokenAsync(refreshTokenValue);

            if (oldRefreshToken == null)
                throw new TokenNotFoundException("Token Not Found");

            // 2. User match
            if (oldRefreshToken.UserId != userId)
                throw new InvalidCredentialsException("User Not Matched");

            // 3. Session match
            if (oldRefreshToken.SessionId != sessionId)
                throw new InvalidCredentialsException("Session Not Matched");

            // 4. Expiry check
            if (oldRefreshToken.ExpiresAt <= DateTime.UtcNow)
                throw new TokenExpiredException(
                    oldRefreshToken.ExpiresAt.ToString());

            // 5. Revoked check
            if (oldRefreshToken.IsRevoked)
                throw new TokenRevokedException(
                    "Refresh Token has already been revoked.");

            // 6. User load karo agar navigation property loaded nahi hai
            var user = oldRefreshToken.User;

            if (user == null)
                throw new UserNotFoundException("User Not Found");

            // 7. OLD Refresh Token revoke
            oldRefreshToken.IsRevoked = true;

            await userepo.UpdateRefreshTokenAsync(oldRefreshToken);

            // 8. Same SessionId ke saath NEW Refresh Token
            var refreshTokenDTO = new RefreshTokenDTO
            {
                user = user,
                SessionId = oldRefreshToken.SessionId
            };

            var newRefreshToken =
                jwt.GenerateRefreshToken(refreshTokenDTO);

            // 9. NEW Access Token
            var newAccessToken =
                jwt.GenerateAccessToken(
                    user,
                    oldRefreshToken.SessionId);

            // 10. New Refresh Token DB me save
            await userepo.AddRefreshTokenAsync(newRefreshToken);

            // 11. Client ko new pair
            return new ResponseDTO
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken.Token
            };
        }
        public async Task<bool> LogOutAsync(string RefreshToken)
        {
            var refreshToken = await userepo.GetRefreshTokenAsync(RefreshToken);
            if (refreshToken == null)
            {
                throw new TokenNotFoundException("Token Not Found");
            }
            await userepo.RevokeRefreshToken(refreshToken.SessionId);
            return true;
        }

        public async Task LogOutFromAllAsync(int Id)
        {
            await userepo.RevokeAllRefreshTokensAsync(Id);
        }

        public async Task RemoveAsync(int id)
        {
            var user = await userepo.GetUserByIdAsync(id);
            if (user == null)
            {
                throw new UserNotFoundException("Invalid User Id");
            }
            await LogOutFromAllAsync(id);
            await userepo.RemoveUserAsync(user);
        }
        public async Task AssignRoleAsync(
    int ownerId,
    int userId,
    Role role)
        {
            // Owner ko DB se nikalo
            var owner = await userepo.GetUserByIdAsync(ownerId);

            if (owner == null)
                throw new UserNotFoundException("Owner Not Found");

            // Owner hi role assign kar sakta hai
            if (owner.Role != Role.Owner)
                throw new UnauthorizedAccessException(
                    "Only Owner can assign roles.");

            // Admin/Recruiter hi assign kar sakte hain
            if (role == Role.Owner)
                throw new InvalidOperationException(
                    "Owner role cannot be assigned.");

            // Target user
            var user = await userepo.GetUserByIdAsync(userId);

            if (user == null)
                throw new UserNotFoundException("User Not Found");

            // Same company check
            if (user.CompanyId != owner.CompanyId)
                throw new UnauthorizedAccessException(
                    "You cannot assign role to another company user.");

            // Role assign
            user.Role = role;

            await userepo.UpdateAsync(user);
        }


        //internal services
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

        private async Task<ResponseDTO> GetAllTokensAsync(RefreshTokenDTO refresh)
        {
            var refreshToken = jwt.GenerateRefreshToken(refresh);
            var Access = jwt.GenerateAccessToken(refreshToken.User!, refreshToken.SessionId);

            await userepo.AddRefreshTokenAsync(refreshToken);

            return new ResponseDTO
            {
                AccessToken = Access,
                RefreshToken = refreshToken.Token,
            };
        }
    }
}
