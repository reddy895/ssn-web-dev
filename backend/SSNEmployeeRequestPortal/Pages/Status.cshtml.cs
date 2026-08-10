using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace SSNEmployeeRequestPortal.Pages;

[Authorize(Roles = "Employee,Admin")]
public class StatusModel : PageModel
{
    private readonly AppDb _db;

    public StatusModel(AppDb db)
    {
        _db = db;
    }

    [BindProperty]
    public StatusSearchInput Search { get; set; } = new();

    public List<EmployeeRequest> Results { get; set; } = new();
    public string? InfoMessage { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync(string? employeeId, long? requestId)
    {
        if (string.IsNullOrWhiteSpace(employeeId) && User.IsInRole("Employee"))
        {
            employeeId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        if (!string.IsNullOrWhiteSpace(employeeId))
        {
            Search.EmployeeId = employeeId;
            Search.RequestId = requestId;
            Results = await _db.GetAllAsync(employeeId: Search.EmployeeId, requestId: Search.RequestId);
            if (Results.Count == 0)
            {
                InfoMessage = "No request found for the entered Employee ID / Request ID.";
            }
        }
    }

    public async Task OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            ErrorMessage = "Please enter Employee ID. Request ID is optional.";
            return;
        }

        Results = await _db.GetAllAsync(employeeId: Search.EmployeeId, requestId: Search.RequestId);
        if (Results.Count == 0)
        {
            InfoMessage = "No request found for the entered Employee ID / Request ID.";
        }
    }

    public string GetTypeName(string requestType)
    {
        return requestType switch
        {
            "OT" => "OT",
            "Meal" => "Lunch/Dinner",
            "SalarySlip" => "Salary Slip",
            _ => "Leave"
        };
    }

    public string GetDetails(EmployeeRequest item)
    {
        return item.RequestType switch
        {
            "Leave" => $"{item.LeaveFrom:dd-MMM-yyyy} to {item.LeaveTo:dd-MMM-yyyy}",
            "OT" => $"{item.OtDate:dd-MMM-yyyy}, {item.OtStartTime} - {item.OtEndTime}",
            "Meal" => $"{item.MealType} on {item.MealDate:dd-MMM-yyyy}",
            "SalarySlip" => item.SalaryMonth is > 0 && item.SalaryYear is > 0
                ? $"{new DateTime(item.SalaryYear.Value, item.SalaryMonth.Value, 1):MMMM yyyy}"
                : "Salary slip request",
            _ => "-"
        };
    }
}

public class StatusSearchInput
{
    [Required, Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    [Display(Name = "Request ID")]
    public long? RequestId { get; set; }
}
