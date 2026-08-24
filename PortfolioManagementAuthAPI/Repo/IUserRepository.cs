using PortfolioManagementAuthAPI.Models;

namespace PortfolioManagementAuthAPI.Repo
{
    public interface IUserRepository
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByIdAsync(int Id);
        Task<List<RefreshToken>> GetRefreshTokensByUserIdAsync(int Id);
        Task<RefreshToken?> GetRefreshTokenAsync(string refreshToken);
        Task<User> AddUserAsync(User user);
        Task AddRefreshTokenAsync(RefreshToken refreshToken);
        Task<RefreshToken?> GetRefreshTokenBySessionIdAsync(Guid SessionId);
        Task UpdateRefreshTokenAsync(RefreshToken refreshToken); 
        Task RevokeRefreshToken(Guid SessionId);
        Task RemoveRefreshTokenAsync(RefreshToken token);
        Task RevokeAllRefreshTokensAsync(int UserId);
        Task RemoveUserAsync(User user);
        Task UpdateAsync(User user);
    }
}