# ?? Device Binding Authentication - ASP.NET Core POC

A proof-of-concept implementation of **hardware/device-level authentication** for ASP.NET Core Razor Pages applications. This system ensures that each user account can only be accessed from a single, pre-registered device, providing an additional layer of security beyond traditional username/password authentication.

![.NET 8.0](https://img.shields.io/badge/.NET-8.0-512BD4)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Razor%20Pages-512BD4)
![License](https://img.shields.io/badge/license-MIT-green)

## ?? Features

### Core Security Features
- ? **Device Binding**: Each user account is bound to a single device
- ? **Hardware-Level Authentication**: Uses browser localStorage for persistent device identification
- ? **Multi-Device Detection**: Automatically blocks login attempts from unauthorized devices
- ? **Admin Approval System**: New user registrations require admin approval
- ? **User Management Panel**: Admin dashboard for approving/revoking user access

### Technical Features
- ? Built with **ASP.NET Core 8.0** Razor Pages
- ? Cookie-based authentication
- ? In-memory storage (easily replaceable with database)
- ? Real-time security event logging
- ? Local network support (multi-PC testing)
- ? Responsive UI design

## ?? Quick Start

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- Any modern web browser

### Installation

1. **Clone the repository**
```bash
git clone https://github.com/yourusername/LicensingSecurityPOC.git
cd LicensingSecurityPOC
```

2. **Run the application**
```bash
dotnet run
```

3. **Access the application**
- Local: `http://localhost:5000`
- Network: Check console output for network IP addresses

### Default Credentials
```
Username: admin
Password: 123
```

## ?? How It Works

### 1. Device ID Generation
When a user first visits the application, a unique Device ID (GUID) is generated and stored in the browser's localStorage:

```javascript
Device ID: xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx
```

This ID is:
- ? Persistent across browser sessions
- ? Unique per browser/device
- ? Not transferable to other devices

### 2. First-Time Login Flow
```
User Login ? Credentials Validated ? Device ID Registered ? Access Granted
```

### 3. Subsequent Login Flow
```
User Login ? Credentials Validated ? Device ID Checked
    ?? Match Found ? Access Granted ?
    ?? Mismatch ? Access Denied ??
```

### 4. Security Event Logging
All security events are logged to the console:
```
=== SECURITY ALERT ===
User: admin
Trusted Device: aaaa-bbbb-cccc-dddd
Attempted Device: xxxx-yyyy-zzzz-wwww
Time: 2024-01-15 14:30:25
=====================
```

## ?? User Registration & Admin Approval

### New User Registration
1. Navigate to `/Register`
2. Enter username and password
3. Submit registration (status: **Pending Approval**)

### Admin Approval Process
1. Admin logs in with `admin/123`
2. Navigate to **User Management** (?? Kullanýcý Yönetimi)
3. View all registered users
4. Approve or revoke user access
5. Approved users can now log in

### Registration Features
- ? Username uniqueness validation
- ? Password confirmation
- ? Automatic approval status tracking
- ? Admin-only management panel

## ?? Network Access (Multi-PC Testing)

### Enable Network Access

1. **Find Server IP Address**
```bash
ipconfig
```
Look for `IPv4 Address` (e.g., `192.168.1.100`)

2. **Open Firewall Port (Windows)**
```powershell
# Run PowerShell as Administrator
New-NetFirewallRule -DisplayName "ASP.NET Core Port 5000" -Direction Inbound -LocalPort 5000 -Protocol TCP -Action Allow
```

3. **Access from Another Device**
```
http://192.168.1.100:5000
```

### Testing Device Binding Across Devices

1. **PC 1**: Login as admin ? Device gets bound
2. **PC 2**: Try to login as admin ? **Access Denied** ??
3. Console shows security alert with both Device IDs

## ?? Project Structure

```
LicensingSecurityPOC/
??? Models/
?   ??? User.cs                    # User model with approval status
??? Pages/
?   ??? Login.cshtml              # Login page with device binding
?   ??? Login.cshtml.cs
?   ??? Register.cshtml           # User registration page
?   ??? Register.cshtml.cs
?   ??? Dashboard.cshtml          # Main dashboard
?   ??? Dashboard.cshtml.cs
?   ??? AdminUserManagement.cshtml # Admin user management
?   ??? AdminUserManagement.cshtml.cs
??? Program.cs                     # Application configuration
??? README.md
```

## ?? Configuration

### In-Memory Storage
Currently using in-memory dictionaries for demonstration:

```csharp
public static Dictionary<string, string> UserDeviceBindings = new Dictionary<string, string>();
public static List<User> RegisteredUsers = new List<User>();
```

### Production Recommendations

For production use, replace in-memory storage with a database:

**SQL Server Example:**
```csharp
public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<DeviceBinding> DeviceBindings { get; set; }
}
```

**Entity Framework Migration:**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## ??? Security Considerations

### ? Strengths
- Prevents account sharing
- Protects against credential theft
- Hardware-level authentication
- Real-time security monitoring
- Admin approval workflow

### ?? Considerations
- Device ID stored in localStorage (client-side)
- In-memory storage (data lost on restart)
- No HTTPS in development mode
- Passwords stored in plain text (demo only)

### ?? Production Hardening Checklist

- [ ] Implement database persistence (SQL Server, PostgreSQL, etc.)
- [ ] Hash passwords using `BCrypt` or `PBKDF2`
- [ ] Enable HTTPS/TLS
- [ ] Add server-side device fingerprinting
- [ ] Implement rate limiting
- [ ] Add 2FA/MFA support
- [ ] Setup proper logging (Serilog, NLog)
- [ ] Add session timeout controls
- [ ] Implement account recovery flow
- [ ] Add CSRF protection

## ?? Use Cases

1. **Software Licensing**: Restrict software access to licensed devices
2. **Corporate Security**: Enforce device-based access control
3. **Compliance**: Meet regulatory requirements for device authentication
4. **SaaS Applications**: Prevent account sharing in subscription services
5. **Banking/Finance**: Additional security layer for sensitive operations

## ?? Testing Scenarios

### Scenario 1: Normal Login Flow
1. Open browser ? Login with admin/123
2. Device ID auto-generated and bound
3. Logout and login again ? Success ?

### Scenario 2: Device Mismatch
1. Login on PC 1 ? Success
2. Copy same credentials to PC 2 ? **Denied** ??
3. Check console for security alert

### Scenario 3: User Registration & Approval
1. Register new user ? Status: Pending
2. Try to login ? **Approval Required** ?
3. Admin approves user
4. Login successful ? Device binding activated ?

### Scenario 4: Browser Clearing
1. Login successfully
2. Clear browser localStorage
3. New Device ID generated
4. Login attempt ? **Access Denied** (old device bound)

## ?? Future Enhancements

- [ ] Database persistence layer
- [ ] Device management (allow multiple trusted devices)
- [ ] Device removal/reset functionality
- [ ] Email notifications for new device attempts
- [ ] Geolocation tracking
- [ ] Browser fingerprinting integration
- [ ] REST API endpoints
- [ ] Mobile app support
- [ ] Two-factor authentication (2FA)
- [ ] Account recovery workflow

## ?? Contributing

Contributions are welcome! Please feel free to submit a Pull Request.

1. Fork the repository
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## ?? License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## ????? Author

Created as a proof-of-concept for device-based authentication systems.

## ?? Acknowledgments

- ASP.NET Core Team for the excellent framework
- Community feedback and contributions

---

? **Star this repository** if you found it helpful!

?? **Found a bug?** [Open an issue](https://github.com/yourusername/LicensingSecurityPOC/issues)

?? **Have an idea?** [Start a discussion](https://github.com/yourusername/LicensingSecurityPOC/discussions)
