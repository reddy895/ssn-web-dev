using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Services;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace SSNEmployeeRequestPortal.Pages;

public class LoginModel : PageModel
{
    private readonly IConfiguration _configuration;
    private readonly AppDb _db;
    private readonly OtpNotifier _otpNotifier;
    private readonly WhatsAppNotifier _whatsAppNotifier;
    private readonly JwtService _jwtService;

    public LoginModel(IConfiguration configuration, AppDb db, OtpNotifier otpNotifier, WhatsAppNotifier whatsAppNotifier, JwtService jwtService)
    {
        _configuration = configuration;
        _db = db;
        _otpNotifier = otpNotifier;
        _whatsAppNotifier = whatsAppNotifier;
        _jwtService = jwtService;
    }

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public bool RequireOtp { get; set; }
    public string? TargetMobile { get; set; }
    public string? TargetEmail { get; set; }
    public string? WhatsAppLink { get; set; }

    public string? ErrorMessage { get; set; }
    public string? InfoMessage { get; set; }

    public void OnGet(string? mode = null)
    {
        if (string.Equals(mode, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            Input.LoginType = "Admin";
            Input.UserId = "admin";
        }
        else
        {
            Input.LoginType = "Employee";
        }

        InfoMessage = "Enter your User ID / Email / Mobile and Password. Verified credentials will trigger 2FA OTP authorization via WhatsApp.";
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        // STEP 2: OTP Authorization Verification
        if (Input.IsOtpStep)
        {
            if (string.IsNullOrWhiteSpace(Input.PendingUserId) || string.IsNullOrWhiteSpace(Input.OtpCode))
            {
                ErrorMessage = "Please enter the 6-digit OTP code sent to your registered WhatsApp mobile / Email.";
                RestoreOtpState();
                return Page();
            }

            var otpValid = await _db.ValidateOtpAsync(Input.PendingUserId, Input.OtpCode.Trim());
            if (!otpValid)
            {
                ErrorMessage = "Invalid or expired OTP code. Access denied.";
                RestoreOtpState();
                return Page();
            }

            // OTP verified! Finalize sign in & Issue JWT Token
            var userId = Input.PendingUserId;
            var name = Input.PendingName ?? Input.PendingUserId;
            var role = Input.PendingLoginType ?? "Employee";
            var dept = Input.PendingDepartment;

            await SignInUserAsync(userId, name, role, dept);

            // Generate & Attach JWT Token Cookie
            var jwtToken = _jwtService.GenerateToken(userId, name, role, Input.TargetMobile, Input.TargetEmail, dept);
            Response.Cookies.Append("jwt_token", jwtToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(1)
            });

            var redirectTarget = string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ? "/Admin/Index" : "/Index";
            return LocalRedirect(SafeReturnUrl(returnUrl, redirectTarget));
        }

        // STEP 1: Strict Credential Validation
        if (!ModelState.IsValid)
        {
            ErrorMessage = "Please enter your User ID / Email / Mobile and password.";
            return Page();
        }

        if (string.Equals(Input.LoginType, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            var adminUser = await _db.GetAdminUserByMobileOrEmailAsync(Input.UserId.Trim());
            var primaryAdminId = await _db.GetSettingAsync("AdminUserId", "admin");
            var primaryAdminPassword = await _db.GetSettingAsync("AdminPassword", _configuration["Admin:Password"] ?? "admin123");
            var primaryAdminEmail = await _db.GetSettingAsync("AdminEmail", "admin@ssninfotech.com");
            var primaryAdminMobile = await _db.GetSettingAsync("AdminMobile", "919888888888");

            var adminUserId = adminUser?.AdminUserId ?? primaryAdminId;
            var adminPassword = adminUser?.PasswordHash ?? primaryAdminPassword;
            var adminName = adminUser?.FullName ?? "Admin / HR";
            var adminEmail = adminUser?.Email ?? primaryAdminEmail;
            var adminMobile = adminUser?.Mobile ?? primaryAdminMobile;

            var adminUserMatch = string.Equals(Input.UserId.Trim(), adminUserId, StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(Input.UserId.Trim(), adminEmail, StringComparison.OrdinalIgnoreCase) ||
                                 string.Equals(Input.UserId.Trim(), adminMobile, StringComparison.OrdinalIgnoreCase) ||
                                 (adminUser != null);

            if (!adminUserMatch || !string.Equals(Input.Password, adminPassword, StringComparison.Ordinal))
            {
                ErrorMessage = "Invalid admin username or password. Access denied.";
                return Page();
            }

            // Valid credentials! Generate 2FA OTP & Dispatch via WhatsApp
            var otpCode = OtpNotifier.GenerateSecureOtpCode();
            await _db.CreateOtpAsync(adminUserId, otpCode, adminMobile, adminEmail, TimeSpan.FromMinutes(5));
            var waResult = await _whatsAppNotifier.SendOtpViaWhatsAppAsync(adminMobile, otpCode, adminName);
            WhatsAppLink = waResult.WhatsAppLink;

            RequireOtp = true;
            TargetMobile = OtpNotifier.MaskMobile(adminMobile);
            TargetEmail = OtpNotifier.MaskEmail(adminEmail);

            Input.IsOtpStep = true;
            Input.PendingUserId = adminUserId;
            Input.PendingName = adminName;
            Input.PendingLoginType = "Admin";
            Input.PendingDepartment = null;
            Input.TargetMobile = adminMobile;
            Input.TargetEmail = adminEmail;

            InfoMessage = $"Credentials verified! OTP sent to Admin WhatsApp Mobile ({TargetMobile}) and Email ({TargetEmail}). Enter the 6-digit code below.";
            return Page();
        }

        // Employee credential check
        var employee = await _db.GetEmployeeByIdOrContactAsync(Input.UserId.Trim());
        var employeeDefaultPassword = await _db.GetSettingAsync("EmployeeDefaultPassword", _configuration["Employee:DefaultPassword"] ?? "1234");
        var employeePassword = string.IsNullOrWhiteSpace(employee?.LoginPassword) ? employeeDefaultPassword : employee!.LoginPassword;
        var passwordOk = employee is not null && string.Equals(Input.Password, employeePassword, StringComparison.Ordinal);

        if (employee is null || !employee.IsActive || !passwordOk)
        {
            ErrorMessage = "Invalid employee username or password. Access denied.";
            return Page();
        }

        // Valid employee credentials! Generate 2FA OTP & Dispatch via WhatsApp
        var empOtp = OtpNotifier.GenerateSecureOtpCode();
        await _db.CreateOtpAsync(employee.EmployeeId, empOtp, employee.Mobile, employee.Email, TimeSpan.FromMinutes(5));
        var empWaResult = await _whatsAppNotifier.SendOtpViaWhatsAppAsync(employee.Mobile ?? "", empOtp, employee.EmployeeName);
        WhatsAppLink = empWaResult.WhatsAppLink;

        RequireOtp = true;
        TargetMobile = OtpNotifier.MaskMobile(employee.Mobile);
        TargetEmail = OtpNotifier.MaskEmail(employee.Email);

        Input.IsOtpStep = true;
        Input.PendingUserId = employee.EmployeeId;
        Input.PendingName = employee.EmployeeName;
        Input.PendingLoginType = "Employee";
        Input.PendingDepartment = employee.Department;
        Input.TargetMobile = employee.Mobile;
        Input.TargetEmail = employee.Email;

        InfoMessage = $"Credentials verified! 2FA OTP sent to Mobile ({TargetMobile}) via WhatsApp. Enter 6-digit code below.";
        return Page();
    }

    private void RestoreOtpState()
    {
        RequireOtp = true;
        TargetMobile = OtpNotifier.MaskMobile(Input.TargetMobile);
        TargetEmail = OtpNotifier.MaskEmail(Input.TargetEmail);
        if (!string.IsNullOrWhiteSpace(Input.TargetMobile))
        {
            WhatsAppLink = $"https://api.whatsapp.com/send?phone={WhatsAppNotifier.NormalizeMobile(Input.TargetMobile)}&text=" + Uri.EscapeDataString($"SSN Infotech Security OTP Code for {Input.PendingName}");
        }
    }

    private async Task SignInUserAsync(string userId, string name, string role, string? department)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId),
            new(ClaimTypes.Name, name),
            new(ClaimTypes.Role, role)
        };
        if (!string.IsNullOrWhiteSpace(department)) claims.Add(new("Department", department));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
    }

    private static string SafeReturnUrl(string? returnUrl, string fallback)
    {
        return !string.IsNullOrWhiteSpace(returnUrl) && returnUrl.StartsWith('/') && !returnUrl.StartsWith("//") ? returnUrl : fallback;
    }
}

public class LoginInput
{
    [Required, Display(Name = "Login Type")]
    public string LoginType { get; set; } = "Employee";

    [Display(Name = "Employee ID / Mobile / Email")]
    public string UserId { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    // 2FA OTP Step State
    public bool IsOtpStep { get; set; }
    public string? PendingUserId { get; set; }
    public string? PendingName { get; set; }
    public string? PendingLoginType { get; set; }
    public string? PendingDepartment { get; set; }

    [Display(Name = "6-Digit Authorization OTP")]
    public string? OtpCode { get; set; }

    public string? TargetMobile { get; set; }
    public string? TargetEmail { get; set; }
}
