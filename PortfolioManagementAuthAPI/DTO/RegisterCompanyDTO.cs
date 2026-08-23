namespace PortfolioManagementAuthAPI.DTO
{
    public class RegisterCompanyDTO
    {
        // Company
        public string CompanyName { get; set; } = string.Empty;
        public string CompanyEmail { get; set; } = string.Empty;
        public string CompanyPhoneNumber { get; set; } = string.Empty;

        // Owner
        public string OwnerName { get; set; } = string.Empty;
        public string OwnerEmail { get; set; } = string.Empty;
        public string OwnerPhoneNumber { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
