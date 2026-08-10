using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace SSNEmployeeRequestPortal.Pages;

[Authorize(Roles = "Employee,Admin")]
public class PayrollSlipModel : PageModel
{
    private readonly AppDb _db;

    public PayrollSlipModel(AppDb db)
    {
        _db = db;
    }

    [BindProperty(SupportsGet = true)]
    [Required, Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    [BindProperty(SupportsGet = true)]
    [Range(1, 12)]
    public int? Month { get; set; }

    [BindProperty(SupportsGet = true)]
    [Range(2000, 2100)]
    public int? Year { get; set; }

    public PayrollRecord? Slip { get; set; }
    public string? Message { get; set; }

    public async Task OnGetAsync()
    {
        Month ??= DateTime.Now.Month;
        Year ??= DateTime.Now.Year;
        if (string.IsNullOrWhiteSpace(EmployeeId) && User.IsInRole("Employee"))
        {
            EmployeeId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }
        if (!string.IsNullOrWhiteSpace(EmployeeId) && Month is >= 1 and <= 12 && Year is >= 2000 and <= 2100)
        {
            Slip = await _db.GetPayrollRecordAsync(EmployeeId, Month.Value, Year.Value);
            if (Slip is null) Message = "No generated payroll slip found. Please contact admin or ask HR to generate payroll for this month.";
        }
    }
}
