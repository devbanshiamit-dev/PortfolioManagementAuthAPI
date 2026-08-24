using Microsoft.IdentityModel.Tokens;
using PortfolioManagementAuthAPI.DTO;
using PortfolioManagementAuthAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace PortfolioManagementAuthAPI.Services
{
    public class JwtMethods : IJwtMethods
    {
        private readonly IConfiguration _conf;

        public JwtMethods(IConfiguration conf)
        {
            _conf = conf;
        }

        public string GenerateAccessToken(User user, Guid SessonId)
        {
            var claim = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString()),
                new Claim("CompanyId", user.CompanyId.ToString()),
                new Claim("SessonId", SessonId.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_conf["Jwt:Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var Token = new JwtSecurityToken(
                issuer: _conf["Jwt:Issuer"],
                audience: _conf["Jwt:Audience"],
                claims: claim,
                expires: DateTime.UtcNow.AddHours(Convert.ToInt32(_conf["Jwt:Expiry"])),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(Token);
        }

        public RefreshToken GenerateRefreshToken(RefreshTokenDTO tokenDTO)
        {
            var token = Convert.ToBase64String(
                RandomNumberGenerator.GetBytes(32));

            return new RefreshToken
            {
                Token = token,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddDays(
                    Convert.ToInt32(_conf["Jwt:Expiry"])),
                IsRevoked = false,

                UserId = tokenDTO.user.Id,
                User = tokenDTO.user,
                SessionId = (Guid)tokenDTO.SessionId
            };
        }

        public ClaimsPrincipal? ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            var key = Encoding.UTF8.GetBytes(_conf["Jwt:Key"]!);

            try
            {
                var principal = tokenHandler.ValidateToken(
                    token,
                    new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer = _conf["Jwt:Issuer"],
                        ValidAudience = _conf["Jwt:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(key),

                        ClockSkew = TimeSpan.Zero
                    },
                    out SecurityToken validatedToken);

                return principal;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                throw;
            }
        }
    }
}
