using PortfolioManagementAuthAPI.Models;

namespace PortfolioManagementAuthAPI.DTO
{
    public class AssignRoleDTO
    {
        public int UserId { get; set; }
        public Role Role { get; set; }
    }
}
