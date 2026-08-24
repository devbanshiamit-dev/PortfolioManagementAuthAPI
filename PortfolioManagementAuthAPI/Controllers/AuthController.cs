using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortfolioManagementAuthAPI.CompanyService;
using PortfolioManagementAuthAPI.DTO;
using PortfolioManagementAuthAPI.Services;
using System.Security.Claims;

namespace PortfolioManagementAuthAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IServices _service;

        public AuthController(IServices service)
        {
            _service = service;
        }

        // =========================
        // REGISTER COMPANY
        // =========================
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterCompanyDTO dto)
        {
            var response = await _service.RegisterCompanyAsync(dto);

            return Ok(response);
        }

        // =========================
        // LOGIN
        // =========================
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(
            [FromBody] LoginDTO dto)
        {
            var response = await _service.LoginAsync(dto);

            return Ok(response);
        }

        [Authorize(Roles = "Owner")]
        [HttpPut("assign-role")]
        public async Task<IActionResult> AssignRole(
    [FromBody] AssignRoleDTO dto)
        {
            var ownerIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(ownerIdClaim, out int ownerId))
                return Unauthorized("Invalid Owner Id.");

            await _service.AssignRoleAsync(
                ownerId,
                dto.UserId,
                dto.Role);

            return Ok(new
            {
                message = "Role assigned successfully."
            });
        }

        // =========================
        // ACCESS TOKEN
        // =========================
        [AllowAnonymous]
        [HttpPost("access-token")]
        public async Task<IActionResult> GetAccessToken()
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var sessionIdClaim =
                User.FindFirst("SessionId")?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized("Invalid UserId.");

            if (!Guid.TryParse(sessionIdClaim, out Guid sessionId))
                return Unauthorized("Invalid SessionId.");

            var response = await _service.GetAccessTokenAsync(
                userId,
                sessionId);

            return Ok(response);
        }

        // =========================
        // REFRESH TOKEN
        // =========================
        [Authorize]
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            var sessionIdClaim =
                User.FindFirst("SessionId")?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized("Invalid UserId.");

            if (!Guid.TryParse(sessionIdClaim, out Guid sessionId))
                return Unauthorized("Invalid SessionId.");

            // Refresh Token client request/header se lena hai
            var refreshToken =
                Request.Headers["X-Refresh-Token"].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(refreshToken))
                return Unauthorized("Refresh Token is missing.");

            var response = await _service.RotateRefreshTokenAsync(
                userId,
                sessionId,
                refreshToken);

            return Ok(response);
        }

        // =========================
        // LOGOUT CURRENT SESSION
        // =========================
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout(
            [FromHeader(Name = "X-Refresh-Token")] string refreshToken)
        {
            var result = await _service.LogOutAsync(refreshToken);

            return Ok(new
            {
                message = "Logged out successfully.",
                success = result
            });
        }

        // =========================
        // LOGOUT ALL DEVICES
        // =========================
        [Authorize]
        [HttpPost("logout-all")]
        public async Task<IActionResult> LogoutAll()
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(userIdClaim, out int userId))
                return Unauthorized("Invalid UserId.");

            await _service.LogOutFromAllAsync(userId);

            return Ok(new
            {
                message = "Logged out from all devices successfully."
            });
        }

        // =========================
        // DELETE USER
        // =========================
        [Authorize]
        [HttpDelete("user/{id}")]
        public async Task<IActionResult> RemoveUser(int id)
        {
            await _service.RemoveAsync(id);

            return Ok(new
            {
                message = "User removed successfully."
            });
        }
    }
}