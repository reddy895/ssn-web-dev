using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Models;
using System.Security.Claims;

namespace SSNEmployeeRequestPortal.Pages;

[Authorize(Roles = "Employee,Admin")]
public class ApplyModel : PageModel
{
    private readonly AppDb _db;

    public ApplyModel(AppDb db)
    {
        _db = db;
    }

    [BindProperty]
    public EmployeeRequest Input { get; set; } = new();

    public string RequestTitle => Input.RequestType switch
    {
        "OT" => "Overtime Apply",
        "Meal" => "Lunch / Dinner Apply",
        "SalarySlip" => "Salary Slip Apply",
        _ => "Leave Apply"
    };

    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync(string? type)
    {
        Input.RequestType = NormalizeType(type);
        Input.SalaryYear = DateTime.Now.Year;
        Input.SalaryMonth = DateTime.Now.Month;

        var employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrWhiteSpace(employeeId) && !string.Equals(employeeId, "admin", StringComparison.OrdinalIgnoreCase))
        {
            var employee = await _db.GetEmployeeAsync(employeeId);
            if (employee is not null)
            {
                Input.EmployeeId = employee.EmployeeId;
                Input.EmployeeName = employee.EmployeeName;
                Input.Department = employee.Department ?? string.Empty;
                Input.EmployeeMobile = employee.Mobile;
            }
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Input.RequestType = NormalizeType(Input.RequestType);
        ValidateByType(Input);

        if (!ModelState.IsValid)
        {
            ErrorMessage = "Please check the required fields and submit again.";
            return Page();
        }

        Input.Status = "Pending";
        Input.CreatedAt = DateTime.UtcNow;
        var id = await _db.InsertAsync(Input);
        return RedirectToPage("/Success", new { id });
    }

    private void ValidateByType(EmployeeRequest input)
    {
        if (input.RequestType == "Leave")
        {
            if (input.LeaveFrom is null) ModelState.AddModelError("Input.LeaveFrom", "Leave From is required.");
            if (input.LeaveTo is null) ModelState.AddModelError("Input.LeaveTo", "Leave To is required.");
            if (input.LeaveFrom > input.LeaveTo) ModelState.AddModelError("Input.LeaveTo", "Leave To must be same or after Leave From.");
        }
        else if (input.RequestType == "OT")
        {
            if (input.OtDate is null) ModelState.AddModelError("Input.OtDate", "OT Date is required.");
            if (string.IsNullOrWhiteSpace(input.OtStartTime)) ModelState.AddModelError("Input.OtStartTime", "OT Start Time is required.");
            if (string.IsNullOrWhiteSpace(input.OtEndTime)) ModelState.AddModelError("Input.OtEndTime", "OT End Time is required.");
        }
        else if (input.RequestType == "Meal")
        {
            if (input.MealDate is null) ModelState.AddModelError("Input.MealDate", "Meal Date is required.");
            if (string.IsNullOrWhiteSpace(input.MealType)) ModelState.AddModelError("Input.MealType", "Meal Type is required.");
        }
        else if (input.RequestType == "SalarySlip")
        {
            if (input.SalaryMonth is null or < 1 or > 12) ModelState.AddModelError("Input.SalaryMonth", "Salary month is required.");
            if (input.SalaryYear is null or < 2000 or > 2100) ModelState.AddModelError("Input.SalaryYear", "Valid salary year is required.");
        }
    }

    private static string NormalizeType(string? type)
    {
        if (string.Equals(type, "OT", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(type, "Overtime", StringComparison.OrdinalIgnoreCase)) return "OT";
        if (string.Equals(type, "Meal", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(type, "Lunch", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(type, "Dinner", StringComparison.OrdinalIgnoreCase)) return "Meal";
        if (string.Equals(type, "SalarySlip", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(type, "Salary", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(type, "Payslip", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(type, "PaySlip", StringComparison.OrdinalIgnoreCase)) return "SalarySlip";
        return "Leave";
    }
}
