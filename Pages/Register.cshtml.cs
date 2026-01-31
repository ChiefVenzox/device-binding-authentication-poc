using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LicensingSecurityPOC.Models;

namespace LicensingSecurityPOC.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string ConfirmPassword { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;
        public string SuccessMessage { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Kullanýcý adý ve þifre alanlarý boþ býrakýlamaz.";
                return Page();
            }

            if (Password != ConfirmPassword)
            {
                ErrorMessage = "Þifreler eþleþmiyor.";
                return Page();
            }

            if (Username.ToLower() == Program.ADMIN_USERNAME.ToLower())
            {
                ErrorMessage = "Bu kullanýcý adý kullanýlamaz.";
                return Page();
            }

            if (Program.RegisteredUsers.Any(u => u.Username.ToLower() == Username.ToLower()))
            {
                ErrorMessage = "Bu kullanýcý adý zaten kayýtlý.";
                return Page();
            }

            var newUser = new User
            {
                Username = Username,
                Password = Password,
                IsApproved = false,
                RegisteredDate = DateTime.Now
            };

            Program.RegisteredUsers.Add(newUser);

            Console.WriteLine("=== YENÝ KULLANICI KAYDI ===");
            Console.WriteLine($"Kullanýcý: {Username}");
            Console.WriteLine($"Kayýt Tarihi: {DateTime.Now}");
            Console.WriteLine($"Onay Durumu: Beklemede");
            Console.WriteLine("===========================");

            SuccessMessage = "? Kaydýnýz baþarýyla oluþturuldu! Admin onayýndan sonra giriþ yapabileceksiniz.";
            
            return Page();
        }
    }
}
