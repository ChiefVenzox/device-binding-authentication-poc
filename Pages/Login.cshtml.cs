using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using LicensingSecurityPOC.Models;

namespace LicensingSecurityPOC.Pages
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; } = string.Empty;

        [BindProperty]
        public string Password { get; set; } = string.Empty;

        [BindProperty]
        public string DeviceId { get; set; } = string.Empty;

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            // Display login page
        }

        public async Task<IActionResult> OnPostAsync()
        {
            // STEP 1: Validate Credentials
            bool isAdmin = (Username == Program.ADMIN_USERNAME && Password == Program.ADMIN_PASSWORD);
            User? registeredUser = null;

            if (!isAdmin)
            {
                registeredUser = Program.RegisteredUsers.FirstOrDefault(u => 
                    u.Username.ToLower() == Username.ToLower() && u.Password == Password);

                if (registeredUser == null)
                {
                    ErrorMessage = "? Geçersiz kullanýcý adý veya þifre.";
                    return Page();
                }

                if (!registeredUser.IsApproved)
                {
                    ErrorMessage = "? Hesabýnýz henüz admin tarafýndan onaylanmamýþtýr. Lütfen onay bekleyin.";
                    return Page();
                }
            }

            // STEP 2: Device Binding Security Logic
            // Check if this user has a registered device
            if (Program.UserDeviceBindings.ContainsKey(Username))
            {
                // User has a bound device - validate it
                string trustedDeviceId = Program.UserDeviceBindings[Username];

                if (trustedDeviceId != DeviceId)
                {
                    // SECURITY BREACH: Different device detected!
                    ErrorMessage = "?? GÜVENLÝK UYARISI: Eriþim reddedildi! Bu hesap baþka bir cihaza baðlý.";
                    
                    // Log the security event (in production, log to file/database)
                    Console.WriteLine("=== GÜVENLÝK UYARISI ===");
                    Console.WriteLine($"Kullanýcý: {Username}");
                    Console.WriteLine($"Güvenilir Cihaz: {trustedDeviceId}");
                    Console.WriteLine($"Denenen Cihaz: {DeviceId}");
                    Console.WriteLine($"Zaman: {DateTime.Now}");
                    Console.WriteLine("=====================");

                    return Page();
                }

                // Device matches - Allow login
                Console.WriteLine($"? Yetkili giriþ: {Username} güvenilir cihazdan");
            }
            else
            {
                // FIRST TIME LOGIN: Register this device for the user
                Program.UserDeviceBindings[Username] = DeviceId;
                
                if (registeredUser != null)
                {
                    registeredUser.DeviceId = DeviceId;
                }
                
                Console.WriteLine("=== YENÝ CÝHAZ BAÐLAMA ===");
                Console.WriteLine($"Kullanýcý: {Username}");
                Console.WriteLine($"Cihaz ID: {DeviceId}");
                Console.WriteLine($"Zaman: {DateTime.Now}");
                Console.WriteLine("=========================");
            }

            // STEP 3: Create Authentication Cookie
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, Username),
                new Claim("DeviceId", DeviceId)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(1)
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            // STEP 4: Redirect to Dashboard
            return RedirectToPage("/Dashboard");
        }
    }
}
