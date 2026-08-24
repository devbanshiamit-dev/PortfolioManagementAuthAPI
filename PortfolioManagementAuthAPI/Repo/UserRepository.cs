using Microsoft.EntityFrameworkCore;
using PortfolioManagementAuthAPI.Data;
using PortfolioManagementAuthAPI.Models;
using PortfolioManagementAuthAPI.PasswordSecurity;

namespace PortfolioManagementAuthAPI.Repo
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<UserRepository> _logger;

        public UserRepository(ApplicationDbContext context, ILogger<UserRepository> logger)
        {
            _context = context;
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        // Finding User In DataBase 
        public async Task<User?> GetUserByEmailAsync(string email)
        {
            _logger.LogInformation("Fetching user with email {Email}", email);

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Email == email);

            if(user == null)
                _logger.LogWarning("User not found for email {Email}", email);
            
            return user;
        }
        public async Task<User?> GetUserByIdAsync(int Id)
        {
            _logger.LogInformation("Fetching user with Id {Id}", Id);

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == Id);

            if (user == null)
                _logger.LogWarning("User not found for Id {Id}", Id);

            return user;
        }

        //Finding RefreshToken In DataBase
        public async Task<List<RefreshToken>> GetRefreshTokensByUserIdAsync(int Id)
        {
            _logger.LogInformation("Fetching All Users RefreshTokens for User {UserId}", Id);

            var Tokens = await _context.UserRefreshTokens.Where(x => x.UserId == Id).ToListAsync();

            if (!Tokens.Any())
            {
                _logger.LogWarning("No Tokens Are Found for User {UserId}",Id);
            }

            return Tokens;
        }
        public async Task<RefreshToken?> GetRefreshTokenAsync(string refreshToken)
        {
            _logger.LogInformation(
                "Fetching refresh token");

            var token = await _context.UserRefreshTokens
                .FirstOrDefaultAsync(x => x.Token == refreshToken);

            if (token == null)
            {
                _logger.LogWarning(
                    "Refresh token not found");
            }

            return token;
        }
        public async Task<RefreshToken?> GetRefreshTokenBySessionIdAsync(Guid SessionId)
        {
            var token = await _context.UserRefreshTokens.FirstOrDefaultAsync(t => t.SessionId == SessionId);
            return token;
        }
        public async Task RevokeRefreshToken(Guid SessionId)
        {
            var refreshToken = await _context.UserRefreshTokens.FirstAsync(t => t.SessionId == SessionId);
            refreshToken.IsRevoked = true;
        }
        
        //Adding Data In DataBase
        public async Task<User> AddUserAsync(User user)
        {
            _logger.LogInformation(
                "Adding user {UserName}",
                user.UserName);

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return user;
        }

        public async Task AddRefreshTokenAsync(RefreshToken refreshToken)
        {
            _logger.LogInformation(
                "Adding refresh token for user {UserId}",
                refreshToken.UserId);

            await _context.UserRefreshTokens.AddAsync(refreshToken);
            await _context.SaveChangesAsync();
        }

        //Deleting Tokens In DataBase
        public async Task RemoveRefreshTokenAsync(RefreshToken token)
        {
            _logger.LogInformation(
                 "Removing refresh token for user {UserId}",
                  token.UserId);
            _context.UserRefreshTokens.Remove(token);
            await _context.SaveChangesAsync();
        }
        public async Task RevokeAllRefreshTokensAsync(int UserId)
        {
            var Tokens = await _context.UserRefreshTokens.Where(x => x.UserId == UserId).ToListAsync();
            _context.UserRefreshTokens.RemoveRange(Tokens);

            await _context.SaveChangesAsync();
        }
        public async Task RemoveUserAsync(User user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(User user)
        {
            await _context.SaveChangesAsync();
        }
        public async Task UpdateRefreshTokenAsync(RefreshToken refreshToken)
        {
            await _context.SaveChangesAsync();
        }
    }
}