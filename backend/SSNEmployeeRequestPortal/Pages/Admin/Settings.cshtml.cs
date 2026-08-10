using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using System.ComponentModel.DataAnnotations;

namespace SSNEmployeeRequestPortal.Pages.Admin;

[Authorize(Roles = "Admin")]
public class SettingsModel : PageModel
{
    private readonly AppDb _db;

    public SettingsModel(AppDb db)
    {
        _db = db;
    }

    [BindProperty]
    public PasswordSettingsInput Input { get; set; } = new();

    public string? Message { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        Input.AdminUserId = await _db.GetSettingAsync("AdminUserId", "admin");
        Input.AdminEmail = await _db.GetSettingAsync("AdminEmail", "admin@ssninfotech.com");
        Input.AdminMobile = await _db.GetSettingAsync("AdminMobile", "919888888888");
        Input.EmployeeDefaultPassword = await _db.GetSettingAsync("EmployeeDefaultPassword", "1234");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            ErrorMessage = "Please check all settings fields.";
            return Page();
        }

        var currentPassword = await _db.GetSettingAsync("AdminPassword", "admin123");
        if (!string.Equals(Input.CurrentAdminPassword, currentPassword, StringComparison.Ordinal))
        {
            ErrorMessage = "Current admin password is incorrect.";
            return Page();
        }

        if (!string.Equals(Input.NewAdminPassword, Input.ConfirmAdminPassword, StringComparison.Ordinal))
        {
            ErrorMessage = "New admin password and confirmation do not match.";
            return Page();
        }

        await _db.SetSettingAsync("AdminUserId", Input.AdminUserId.Trim());
        await _db.SetSettingAsync("AdminEmail", Input.AdminEmail.Trim());
        await _db.SetSettingAsync("AdminMobile", Input.AdminMobile.Trim());
        await _db.SetSettingAsync("AdminPassword", Input.NewAdminPassword);
        await _db.SetSettingAsync("EmployeeDefaultPassword", Input.EmployeeDefaultPassword);

        Message = "Admin security credentials, mobile/email contact, and default employee password updated.";
        Input.CurrentAdminPassword = string.Empty;
        Input.NewAdminPassword = string.Empty;
        Input.ConfirmAdminPassword = string.Empty;
        return Page();
    }
}

public class PasswordSettingsInput
{
    [Required, Display(Name = "Admin Login ID")]
    public string AdminUserId { get; set; } = "admin";

    [Required, EmailAddress, Display(Name = "Admin Registered Email (for 2FA OTP)")]
    public string AdminEmail { get; set; } = "admin@ssninfotech.com";

    [Required, Display(Name = "Admin Mobile Number (for 2FA OTP)")]
    public string AdminMobile { get; set; } = "919888888888";

    [Required, Display(Name = "Current Admin Password")]
    public string CurrentAdminPassword { get; set; } = string.Empty;

    [Required, MinLength(4), Display(Name = "New Admin Password")]
    public string NewAdminPassword { get; set; } = string.Empty;

    [Required, MinLength(4), Display(Name = "Confirm New Admin Password")]
    public string ConfirmAdminPassword { get; set; } = string.Empty;

    [Required, MinLength(4), Display(Name = "Default Employee Password")]
    public string EmployeeDefaultPassword { get; set; } = "1234";
}
