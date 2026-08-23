using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PortfolioManagementAuthAPI.CompanyService;

using PortfolioManagementAuthAPI.DTO;

namespace PortfolioManagementAuthAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewController : ControllerBase
    {
        private readonly IServices ser;
        public NewController(IServices ser)
        {
            this.ser = ser;
        }
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterCompanyDTO dto)
        {
            var token = await ser.RegisterCompanyAsync(dto);
            return Ok(token);
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDTO dto)
        {
            var token = await ser.LoginAsync(dto);
            return Ok(token);
        }
    }
}
