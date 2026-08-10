using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Services;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace SSNEmployeeRequestPortal.Pages.Admin;

public class RegisterModel : PageModel
{
    private readonly AppDb _db;
    private readonly OtpNotifier _otpNotifier;
    private readonly WhatsAppNotifier _whatsAppNotifier;
    private readonly JwtService _jwtService;

    public RegisterModel(AppDb db, OtpNotifier otpNotifier, WhatsAppNotifier whatsAppNotifier, JwtService jwtService)
    {
        _db = db;
        _otpNotifier = otpNotifier;
        _whatsAppNotifier = whatsAppNotifier;
        _jwtService = jwtService;
    }

    [BindProperty]
    public AdminRegisterInput Input { get; set; } = new();

    public bool IsOtpStep { get; set; }
    public string? WhatsAppLink { get; set; }
    public string? ErrorMessage { get; set; }
    public string? InfoMessage { get; set; }
    public string? SuccessToken { get; set; }

    public void OnGet()
    {
        InfoMessage = "Register Admin Account. An authorization OTP code will be sent directly to your Mobile number via WhatsApp.";
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // STEP 2: WhatsApp OTP Verification
        if (Input.IsOtpStep)
        {
            if (string.IsNullOrWhiteSpace(Input.OtpCode))
            {
                ErrorMessage = "Please enter the 6-digit OTP received on your WhatsApp number.";
                RestoreOtpState();
                return Page();
            }

            var otpValid = await _db.ValidateOtpAsync(Input.PendingAdminUserId, Input.OtpCode.Trim());
            if (!otpValid)
            {
                ErrorMessage = "Invalid or expired WhatsApp OTP code. Please verify and try again.";
                RestoreOtpState();
                return Page();
            }

            // OTP Verified! Register Admin User in DB
            await _db.RegisterAdminUserAsync(
                Input.PendingAdminUserId,
                Input.PendingFullName,
                Input.PendingEmail,
                Input.PendingMobile,
                Input.PendingPassword
            );

            // Generate JWT Token for Admin
            var jwtToken = _jwtService.GenerateToken(
                Input.PendingAdminUserId,
                Input.PendingFullName,
                "Admin",
                Input.PendingMobile,
                Input.PendingEmail
            );

            // Set Cookie for Browser Session
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, Input.PendingAdminUserId),
                new(ClaimTypes.Name, Input.PendingFullName),
                new(ClaimTypes.Role, "Admin"),
                new("Mobile", Input.PendingMobile),
                new(ClaimTypes.Email, Input.PendingEmail)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            // Also attach JWT cookie
            Response.Cookies.Append("jwt_token", jwtToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(1)
            });

            SuccessToken = jwtToken;
            InfoMessage = "Admin registration completed successfully! Your WhatsApp mobile number and JWT authentication credentials have been verified.";
            return Page();
        }

        // STEP 1: Admin Form Registration & WhatsApp OTP Dispatch
        if (!ModelState.IsValid)
        {
            ErrorMessage = "Please complete all required admin registration fields.";
            return Page();
        }

        if (!string.Equals(Input.Password, Input.ConfirmPassword, StringComparison.Ordinal))
        {
            ErrorMessage = "Password and Confirm Password do not match.";
            return Page();
        }

        var normalizedMobile = WhatsAppNotifier.NormalizeMobile(Input.Mobile);
        if (string.IsNullOrWhiteSpace(normalizedMobile) || normalizedMobile.Length < 10)
        {
            ErrorMessage = "Please enter a valid 10-digit mobile number for WhatsApp delivery.";
            return Page();
        }

        // Check if Admin ID is taken
        var existingAdmin = await _db.GetAdminUserAsync(Input.AdminUserId.Trim());
        if (existingAdmin != null && existingAdmin.AdminUserId.Equals("admin", StringComparison.OrdinalIgnoreCase) && existingAdmin.PasswordHash != "admin123")
        {
            // Allow updating default admin, but warn if updating customized admin ID
        }

        // Generate 6-digit OTP Code
        var otpCode = OtpNotifier.GenerateSecureOtpCode();
        await _db.CreateOtpAsync(Input.AdminUserId.Trim(), otpCode, normalizedMobile, Input.Email, TimeSpan.FromMinutes(5));

        // Dispatch OTP via WhatsApp!
        var waResult = await _whatsAppNotifier.SendOtpViaWhatsAppAsync(normalizedMobile, otpCode, Input.FullName);
        WhatsAppLink = waResult.WhatsAppLink;

        IsOtpStep = true;
        Input.IsOtpStep = true;
        Input.PendingAdminUserId = Input.AdminUserId.Trim();
        Input.PendingFullName = Input.FullName.Trim();
        Input.PendingEmail = Input.Email?.Trim() ?? "";
        Input.PendingMobile = normalizedMobile;
        Input.PendingPassword = Input.Password;
        Input.TargetWhatsAppMobile = OtpNotifier.MaskMobile(normalizedMobile);

        InfoMessage = $"Verification OTP code sent automatically via WhatsApp to your mobile number ({Input.TargetWhatsAppMobile}). Please enter the 6-digit code received on your phone.";
        return Page();
    }

    private void RestoreOtpState()
    {
        IsOtpStep = true;
        Input.IsOtpStep = true;
        WhatsAppLink = $"https://api.whatsapp.com/send?phone={Input.PendingMobile}&text=" + Uri.EscapeDataString($"SSN Infotech Security: Hello {Input.PendingFullName}, your authorization OTP code is ready.");
    }
}

public class AdminRegisterInput
{
    [Required, Display(Name = "Admin Login ID / Username")]
    public string AdminUserId { get; set; } = string.Empty;

    [Required, Display(Name = "Full Name / HR Name")]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, Display(Name = "Admin Email")]
    public string Email { get; set; } = string.Empty;

    [Required, Display(Name = "Mobile Number (WhatsApp)")]
    public string Mobile { get; set; } = string.Empty;

    [Required, MinLength(4), Display(Name = "Admin Password")]
    public string Password { get; set; } = string.Empty;

    [Required, MinLength(4), Display(Name = "Confirm Password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    // OTP Step State
    public bool IsOtpStep { get; set; }
    public string PendingAdminUserId { get; set; } = string.Empty;
    public string PendingFullName { get; set; } = string.Empty;
    public string PendingEmail { get; set; } = string.Empty;
    public string PendingMobile { get; set; } = string.Empty;
    public string PendingPassword { get; set; } = string.Empty;

    [Display(Name = "6-Digit WhatsApp OTP")]
    public string? OtpCode { get; set; }

    public string? TargetWhatsAppMobile { get; set; }
}
