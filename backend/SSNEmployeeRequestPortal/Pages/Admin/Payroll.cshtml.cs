using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Models;
using SSNEmployeeRequestPortal.Services;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SSNEmployeeRequestPortal.Pages.Admin;

[Authorize(Roles = "Admin")]
public class PayrollModel : PageModel
{
    private readonly AppDb _db;
    private readonly PayrollCalculator _calculator;

    public PayrollModel(AppDb db, PayrollCalculator calculator)
    {
        _db = db;
        _calculator = calculator;
    }

    [BindProperty]
    public PayrollGenerateInput Input { get; set; } = new();

    public List<PayrollRecord> Records { get; set; } = new();
    public string? EmployeeId { get; set; }
    public string? Message { get; set; }

    public async Task OnGetAsync(int? month, int? year, string? employeeId, string? message = null)
    {
        Input.Month = month is >= 1 and <= 12 ? month.Value : DateTime.Now.Month;
        Input.Year = year is >= 2000 and <= 2100 ? year.Value : DateTime.Now.Year;
        Input.AutoPaySundays = true;
        EmployeeId = employeeId;
        Message = message;
        Records = await _db.GetPayrollRecordsAsync(Input.Month, Input.Year, employeeId);
    }

    public async Task<IActionResult> OnPostGenerateAsync()
    {
        if (!ModelState.IsValid)
        {
            Records = await _db.GetPayrollRecordsAsync(DateTime.Now.Month, DateTime.Now.Year);
            return Page();
        }

        var employees = await _db.GetEmployeesAsync(false);
        var allAttendance = await _db.GetAttendanceAsync(Input.Month, Input.Year);
        var generated = 0;

        foreach (var employee in employees)
        {
            var empAttendance = allAttendance
                .Where(a => string.Equals(a.EmployeeId.Trim(), employee.EmployeeId.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList();
            var payroll = _calculator.Calculate(employee, empAttendance, Input.Month, Input.Year, Input.AutoPaySundays);
            await _db.UpsertPayrollRecordAsync(payroll);
            generated++;
        }

        return RedirectToPage("/Admin/Payroll", new { month = Input.Month, year = Input.Year, message = $"Payroll generated for {generated} active employees." });
    }

    public async Task<IActionResult> OnGetExportAsync(int month, int year)
    {
        if (month is < 1 or > 12 || year is < 2000 or > 2100) return BadRequest();
        var csv = await _db.ExportPayrollCsvAsync(month, year);
        var fileName = $"SSN_Payroll_{year}_{month:00}.csv";
        return File(Encoding.UTF8.GetBytes(csv), "text/csv", fileName);
    }
}

public class PayrollGenerateInput
{
    [Required, Range(1, 12)]
    public int Month { get; set; } = DateTime.Now.Month;

    [Required, Range(2000, 2100)]
    public int Year { get; set; } = DateTime.Now.Year;

    [Display(Name = "Auto-pay Sundays as weekly off")]
    public bool AutoPaySundays { get; set; } = true;
}
