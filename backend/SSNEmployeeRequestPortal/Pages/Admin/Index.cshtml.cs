using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Models;
using SSNEmployeeRequestPortal.Services;

namespace SSNEmployeeRequestPortal.Pages.Admin;

[Authorize(Roles = "Admin")]
public class IndexModel : PageModel
{
    private readonly AppDb _db;
    private readonly SmsNotifier _smsNotifier;

    public IndexModel(AppDb db, SmsNotifier smsNotifier)
    {
        _db = db;
        _smsNotifier = smsNotifier;
    }

    public List<EmployeeRequest> Requests { get; set; } = new();
    public RequestSummary Summary { get; set; } = new();
    public string? Status { get; set; }
    public string? RequestType { get; set; }
    public string? EmployeeId { get; set; }

    [TempData]
    public string? FlashMessage { get; set; }

    public async Task OnGetAsync(string? status, string? requestType, string? employeeId)
    {
        Status = status;
        RequestType = requestType;
        EmployeeId = employeeId;
        Summary = await _db.GetRequestSummaryAsync();
        Requests = await _db.GetAllAsync(status, requestType, employeeId);
    }

    public async Task<IActionResult> OnPostAsync(long id, string newStatus, string? adminRemark)
    {
        if (newStatus is not ("Approved" or "Rejected" or "Pending")) newStatus = "Pending";

        await _db.UpdateStatusAsync(id, newStatus, adminRemark);

        var updated = await _db.GetByIdAsync(id);
        if (updated != null && newStatus is "Approved" or "Rejected")
        {
            var result = await _smsNotifier.SendRequestStatusAsync(updated, GetTypeName(updated.RequestType), GetDetails(updated));
            await _db.UpdateNotificationAsync(updated.Id, result.Status, result.Sent ? DateTime.UtcNow : null, result.Details);
            FlashMessage = result.Sent
                ? $"Request #{updated.Id} {newStatus}. Direct SMS sent to {updated.EmployeeMobile}."
                : $"Request #{updated.Id} {newStatus}. SMS not sent: {result.Status}. {result.Details}";
        }
        else
        {
            FlashMessage = $"Request #{id} updated to {newStatus}.";
        }

        return RedirectToPage("/Admin/Index");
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
