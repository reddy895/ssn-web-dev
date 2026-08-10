using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace SSNEmployeeRequestPortal.Pages;

[Authorize(Roles = "Employee,Admin")]
public class SalarySlipModel : PageModel
{
    private readonly AppDb _db;
    private readonly IWebHostEnvironment _env;

    public SalarySlipModel(AppDb db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [BindProperty]
    public SalarySlipSearchInput Search { get; set; } = new();

    public List<SalarySlip> Results { get; set; } = new();
    public string? ErrorMessage { get; set; }
    public string? InfoMessage { get; set; }

    public void OnGet()
    {
        Search.Year = DateTime.Now.Year;
        Search.Month = DateTime.Now.Month;
        if (User.IsInRole("Employee"))
        {
            Search.EmployeeId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }
    }

    public async Task OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            ErrorMessage = "Please enter Employee ID, month, and year.";
            return;
        }

        Results = await _db.GetSalarySlipsAsync(Search.EmployeeId, Search.Month, Search.Year);
        if (Results.Count == 0)
        {
            InfoMessage = "No salary slip found for the selected employee/month/year. Please contact admin or submit a Salary Slip Apply request.";
        }
    }

    public async Task<IActionResult> OnGetDownloadAsync(long id, string employeeId)
    {
        if (string.IsNullOrWhiteSpace(employeeId)) return NotFound();

        var slip = await _db.GetSalarySlipByIdAsync(id);
        if (slip is null || !string.Equals(slip.EmployeeId.Trim(), employeeId.Trim(), StringComparison.OrdinalIgnoreCase))
        {
            return NotFound();
        }

        var filePath = GetSalarySlipFilePath(slip.StoredFileName);
        if (!System.IO.File.Exists(filePath)) return NotFound();

        var downloadName = $"{CleanFileName(slip.EmployeeId)}_SalarySlip_{slip.Year}_{slip.Month:00}.pdf";
        return PhysicalFile(filePath, "application/pdf", downloadName);
    }

    private string GetSalarySlipFilePath(string storedFileName)
    {
        return Path.Combine(_env.ContentRootPath, "Data", "SalarySlips", storedFileName);
    }

    private static string CleanFileName(string value)
    {
        foreach (var c in Path.GetInvalidFileNameChars()) value = value.Replace(c, '_');
        return value.Replace(' ', '_');
    }
}

public class SalarySlipSearchInput
{
    [Required, Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    [Required, Range(1, 12), Display(Name = "Month")]
    public int? Month { get; set; }

    [Required, Range(2000, 2100), Display(Name = "Year")]
    public int? Year { get; set; }
}
