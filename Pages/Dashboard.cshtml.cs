using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LicensingSecurityPOC.Pages
{
    [Authorize]
    public class DashboardModel : PageModel
    {
        public string Username { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;

        public IActionResult OnGet()
        {
            // Get user information from claims
            Username = User.Identity?.Name ?? "Unknown";
            DeviceId = User.FindFirst("DeviceId")?.Value ?? "Unknown";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // Handle logout
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Login");
        }
    }
}
