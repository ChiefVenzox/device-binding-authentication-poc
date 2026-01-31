using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LicensingSecurityPOC.Models;

namespace LicensingSecurityPOC.Pages
{
    [Authorize]
    public class AdminUserManagementModel : PageModel
    {
        public List<User> Users { get; set; } = new List<User>();
        
        [BindProperty]
        public string Username { get; set; } = string.Empty;
        
        public string SuccessMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            if (User.Identity?.Name != Program.ADMIN_USERNAME)
            {
                Response.Redirect("/Dashboard");
                return;
            }

            Users = Program.RegisteredUsers.OrderByDescending(u => u.RegisteredDate).ToList();
        }

        public IActionResult OnPost(string action)
        {
            if (User.Identity?.Name != Program.ADMIN_USERNAME)
            {
                return RedirectToPage("/Dashboard");
            }

            var user = Program.RegisteredUsers.FirstOrDefault(u => u.Username == Username);
            
            if (user != null)
            {
                if (action == "approve")
                {
                    user.IsApproved = true;
                    SuccessMessage = $"'{user.Username}' kullanýcýsý onaylandý.";
                    
                    Console.WriteLine("=== KULLANICI ONAYLANDI ===");
                    Console.WriteLine($"Kullanýcý: {user.Username}");
                    Console.WriteLine($"Onay Tarihi: {DateTime.Now}");
                    Console.WriteLine("===========================");
                }
                else if (action == "revoke")
                {
                    user.IsApproved = false;
                    SuccessMessage = $"'{user.Username}' kullanýcýsýnýn onayý iptal edildi.";
                    
                    Console.WriteLine("=== ONAY ÝPTAL EDÝLDÝ ===");
                    Console.WriteLine($"Kullanýcý: {user.Username}");
                    Console.WriteLine($"Ýptal Tarihi: {DateTime.Now}");
                    Console.WriteLine("==========================");
                }
            }

            Users = Program.RegisteredUsers.OrderByDescending(u => u.RegisteredDate).ToList();
            return Page();
        }
    }
}
