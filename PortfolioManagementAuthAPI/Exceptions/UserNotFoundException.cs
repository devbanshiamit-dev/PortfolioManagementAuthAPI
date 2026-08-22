using PortfolioManagementAuthAPI.Models;

namespace PortfolioManagementAuthAPI.Exceptions
{
    public class UserNotFoundException : Exception
    {
        public UserNotFoundException(string message) : base(message) { }
    }
}
