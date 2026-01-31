using Microsoft.AspNetCore.Authentication.Cookies;
using LicensingSecurityPOC.Models;

namespace LicensingSecurityPOC
{
    public class Program
    {
        // SECURITY CORE: In-Memory Device Binding Storage
        // In production, use a real database (SQL Server, SQLite, etc.)
        public static Dictionary<string, string> UserDeviceBindings = new Dictionary<string, string>();

        // Registered Users (in production use database)
        public static List<User> RegisteredUsers = new List<User>();

        // Hardcoded credentials for demo
        public const string ADMIN_USERNAME = "admin";
        public const string ADMIN_PASSWORD = "123";

        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configure to listen on all interfaces (0.0.0.0) for local network access
            builder.WebHost.UseUrls("http://0.0.0.0:5000");

            // Add Razor Pages
            builder.Services.AddRazorPages();

            // Add Cookie Authentication
            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Login";
                    options.ExpireTimeSpan = TimeSpan.FromHours(1);
                });

            // Add Session support (optional, for demo purposes)
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30);
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            // Configure the HTTP request pipeline
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
            }

            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();
            app.MapRazorPages();

            // Display server info on startup
            Console.WriteLine("=====================================");
            Console.WriteLine("Device Binding Authentication - POC");
            Console.WriteLine("=====================================");
            Console.WriteLine($"Server running on: http://0.0.0.0:5000");
            Console.WriteLine($"Local access: http://localhost:5000");
            Console.WriteLine();
            
            // Display network IP addresses
            Console.WriteLine("Network Access URLs:");
            var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    Console.WriteLine($"  http://{ip}:5000");
                }
            }
            
            Console.WriteLine();
            Console.WriteLine($"Login: admin / 123");
            Console.WriteLine("=====================================");
            Console.WriteLine();
            Console.WriteLine("FIREWALL KOMUTU (PowerShell Admin):");
            Console.WriteLine("New-NetFirewallRule -DisplayName \"ASP.NET Core Port 5000\" -Direction Inbound -LocalPort 5000 -Protocol TCP -Action Allow");
            Console.WriteLine("=====================================");


            app.Run();
        }
    }
}

