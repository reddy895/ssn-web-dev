using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Services;
using System.Security.Claims;

namespace SSNEmployeeRequestPortal.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDb _db;
    private readonly OtpNotifier _otpNotifier;
    private readonly WhatsAppNotifier _whatsAppNotifier;
    private readonly JwtService _jwtService;
    private readonly IConfiguration _configuration;

    public AuthController(AppDb db, OtpNotifier otpNotifier, WhatsAppNotifier whatsAppNotifier, JwtService jwtService, IConfiguration configuration)
    {
        _db = db;
        _otpNotifier = otpNotifier;
        _whatsAppNotifier = whatsAppNotifier;
        _jwtService = jwtService;
        _configuration = configuration;
    }

    [HttpPost("register-admin")]
    public async Task<IActionResult> RegisterAdmin([FromBody] ApiAdminRegisterRequest req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.AdminUserId) || string.IsNullOrWhiteSpace(req.Email) || string.IsNullOrWhiteSpace(req.Mobile) || string.IsNullOrWhiteSpace(req.Password))
        {
            return BadRequest(new { success = false, message = "Please provide AdminUserId, FullName, Email, Mobile, and Password." });
        }

        var adminRegistered = await _db.GetSettingAsync("AdminRegistered", "false");
        var registeredEmail = await _db.GetSettingAsync("AdminEmail", "");

        // STRICT RULE: Only 1 Admin can ever register.
        if (adminRegistered == "true" || !string.IsNullOrWhiteSpace(registeredEmail))
        {
            return StatusCode(403, new { success = false, message = "Registration locked. Only 1 Administrator account is permitted for this portal." });
        }

        var adminUserId = req.AdminUserId.Trim();
        var fullName = string.IsNullOrWhiteSpace(req.FullName) ? "Admin / HR" : req.FullName.Trim();
        var mobile = WhatsAppNotifier.NormalizeMobile(req.Mobile);
        var password = req.Password.Trim();

        await _db.RegisterAdminUserAsync(adminUserId, fullName, emailClean, mobile, password);
        await _db.SetSettingAsync("AdminRegistered", "true");

        var token = _jwtService.GenerateToken(adminUserId, fullName, "Admin", mobile, emailClean);

        return Ok(new
        {
            success = true,
            token,
            tokenType = "Bearer",
            expiresInMinutes = 1440,
            user = new
            {
                userId = adminUserId,
                fullName,
                role = "Admin",
                email = emailClean,
                mobile
            },
            message = "Admin registered successfully. Direct access granted (No OTP required)."
        });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] ApiLoginRequest req)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.UserId) || string.IsNullOrWhiteSpace(req.Password))
        {
            return BadRequest(new { success = false, message = "Please enter Admin UserId / Email and Password." });
        }

        // 1. Check Admin Credentials
        var adminUser = await _db.GetAdminUserByMobileOrEmailAsync(req.UserId.Trim());
        var isPrimaryAdmin = string.Equals(req.UserId.Trim(), await _db.GetSettingAsync("AdminUserId", "admin"), StringComparison.OrdinalIgnoreCase);

        if (adminUser == null && !isPrimaryAdmin)
        {
            return Unauthorized(new { success = false, message = "Access denied. Only Admin has access to the Employee Portal." });
        }

        var adminPassword = adminUser != null ? adminUser.PasswordHash : await _db.GetSettingAsync("AdminPassword", _configuration["Admin:Password"] ?? "admin123");
        if (!string.Equals(req.Password, adminPassword, StringComparison.Ordinal))
        {
            return Unauthorized(new { success = false, message = "Access denied. Only Admin has access to the Employee Portal. Invalid Admin credentials." });
        }

        var targetUserId = adminUser?.AdminUserId ?? "admin";
        var targetName = adminUser?.FullName ?? "Admin / HR";
        var targetMobile = adminUser?.Mobile ?? await _db.GetSettingAsync("AdminMobile", "919888888888");
        var targetEmail = adminUser?.Email ?? await _db.GetSettingAsync("AdminEmail", "admin@ssninfotech.com");

        var token = _jwtService.GenerateToken(targetUserId, targetName, "Admin", targetMobile, targetEmail);
        return Ok(new
        {
            success = true,
            token,
            tokenType = "Bearer",
            expiresInMinutes = 1440,
            user = new { userId = targetUserId, name = targetName, role = "Admin", email = targetEmail, mobile = targetMobile },
            message = "Admin login successful."
        });
    }
            success = true,
            requireOtp = true,
            targetMobile = OtpNotifier.MaskMobile(employee.Mobile),
            message = $"Credentials verified. Authorization OTP code sent automatically via WhatsApp to {OtpNotifier.MaskMobile(employee.Mobile)}."
        });
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult Me()
    {
        var claims = User.Claims.ToDictionary(c => c.Type, c => c.Value);
        return Ok(new
        {
            success = true,
            userId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            name = User.FindFirstValue(ClaimTypes.Name),
            role = User.FindFirstValue(ClaimTypes.Role),
            claims
        });
    }
}

public class ApiAdminRegisterRequest
{
    public string AdminUserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class ApiVerifyOtpRequest
{
    public string PendingAdminUserId { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string OtpCode { get; set; } = string.Empty;
}

public class ApiLoginRequest
{
    public string UserId { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsOtpStep { get; set; }
    public string? OtpCode { get; set; }
}
