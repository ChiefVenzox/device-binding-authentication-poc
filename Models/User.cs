namespace LicensingSecurityPOC.Models
{
    public class User
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public bool IsApproved { get; set; } = false;
        public DateTime RegisteredDate { get; set; } = DateTime.Now;
        public string? DeviceId { get; set; }
    }
}
