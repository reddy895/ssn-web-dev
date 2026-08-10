using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Models;
using System.ComponentModel.DataAnnotations;

namespace SSNEmployeeRequestPortal.Pages.Admin;

[Authorize(Roles = "Admin")]
public class SalarySlipsModel : PageModel
{
    private readonly AppDb _db;
    private readonly IWebHostEnvironment _env;

    public SalarySlipsModel(AppDb db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [BindProperty]
    public SalarySlipUploadInput Input { get; set; } = new();

    public List<SalarySlip> SalarySlips { get; set; } = new();
    public string? EmployeeIdFilter { get; set; }
    public int? MonthFilter { get; set; }
    public int? YearFilter { get; set; }
    public string? Message { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync(string? employeeId, int? month, int? year, string? message = null)
    {
        EmployeeIdFilter = employeeId;
        MonthFilter = month;
        YearFilter = year;
        Message = message;
        Input.Year = DateTime.Now.Year;
        Input.Month = DateTime.Now.Month;
        SalarySlips = await _db.GetSalarySlipsAsync(employeeId, month, year);
    }

    public async Task<IActionResult> OnPostUploadAsync()
    {
        if (Input.File is null || Input.File.Length == 0)
        {
            ModelState.AddModelError("Input.File", "Please select a salary slip PDF file.");
        }
        else if (!string.Equals(Path.GetExtension(Input.File.FileName), ".pdf", StringComparison.OrdinalIgnoreCase))
        {
            ModelState.AddModelError("Input.File", "Only PDF salary slips are allowed.");
        }
        else if (Input.File.Length > 10 * 1024 * 1024)
        {
            ModelState.AddModelError("Input.File", "Maximum file size is 10 MB.");
        }

        if (!ModelState.IsValid)
        {
            ErrorMessage = "Please check the upload details.";
            SalarySlips = await _db.GetSalarySlipsAsync();
            return Page();
        }

        var uploadFolder = GetSalarySlipFolder();
        Directory.CreateDirectory(uploadFolder);

        var safeEmployeeId = CleanFileName(Input.EmployeeId);
        var storedFileName = $"{safeEmployeeId}_{Input.Year}_{Input.Month:00}_{Guid.NewGuid():N}.pdf";
        var filePath = Path.Combine(uploadFolder, storedFileName);

        await using (var stream = System.IO.File.Create(filePath))
        {
            await Input.File!.CopyToAsync(stream);
        }

        await _db.InsertSalarySlipAsync(new SalarySlip
        {
            EmployeeName = Input.EmployeeName,
            EmployeeId = Input.EmployeeId,
            Department = Input.Department,
            Month = Input.Month!.Value,
            Year = Input.Year!.Value,
            OriginalFileName = Path.GetFileName(Input.File.FileName),
            StoredFileName = storedFileName,
            AdminRemark = Input.AdminRemark,
            UploadedAt = DateTime.UtcNow
        });

        return RedirectToPage("/Admin/SalarySlips", new { message = "Salary slip uploaded successfully." });
    }

    public async Task<IActionResult> OnPostDeleteAsync(long id)
    {
        var slip = await _db.GetSalarySlipByIdAsync(id);
        if (slip is not null)
        {
            var filePath = Path.Combine(GetSalarySlipFolder(), slip.StoredFileName);
            if (System.IO.File.Exists(filePath)) System.IO.File.Delete(filePath);
            await _db.DeleteSalarySlipAsync(id);
        }
        return RedirectToPage("/Admin/SalarySlips", new { message = "Salary slip deleted." });
    }

    private string GetSalarySlipFolder()
    {
        return Path.Combine(_env.ContentRootPath, "Data", "SalarySlips");
    }

    private static string CleanFileName(string value)
    {
        foreach (var c in Path.GetInvalidFileNameChars()) value = value.Replace(c, '_');
        return value.Replace(' ', '_');
    }
}

public class SalarySlipUploadInput
{
    [Required, Display(Name = "Employee Name")]
    public string EmployeeName { get; set; } = string.Empty;

    [Required, Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    public string? Department { get; set; }

    [Required, Range(1, 12), Display(Name = "Month")]
    public int? Month { get; set; }

    [Required, Range(2000, 2100), Display(Name = "Year")]
    public int? Year { get; set; }

    [Required, Display(Name = "Salary Slip PDF")]
    public IFormFile? File { get; set; }

    [Display(Name = "Admin Remark")]
    public string? AdminRemark { get; set; }
}
