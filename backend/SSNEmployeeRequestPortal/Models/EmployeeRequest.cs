using System.ComponentModel.DataAnnotations;

namespace SSNEmployeeRequestPortal.Models;

public class EmployeeRequest
{
    public long Id { get; set; }

    [Required, Display(Name = "Employee Name")]
    public string EmployeeName { get; set; } = string.Empty;

    [Required, Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    [Display(Name = "Mobile Number")]
    [Phone]
    public string? EmployeeMobile { get; set; }

    [Required]
    public string Department { get; set; } = string.Empty;

    [Required, Display(Name = "Request Type")]
    public string RequestType { get; set; } = "Leave"; // Leave, OT, Meal, SalarySlip

    [Display(Name = "Leave From")]
    public DateTime? LeaveFrom { get; set; }

    [Display(Name = "Leave To")]
    public DateTime? LeaveTo { get; set; }

    [Display(Name = "OT Date")]
    public DateTime? OtDate { get; set; }

    [Display(Name = "OT Start Time")]
    public string? OtStartTime { get; set; }

    [Display(Name = "OT End Time")]
    public string? OtEndTime { get; set; }

    [Display(Name = "Meal Date")]
    public DateTime? MealDate { get; set; }

    [Display(Name = "Meal Type")]
    public string? MealType { get; set; } // Lunch, Dinner

    [Display(Name = "Salary Month")]
    public int? SalaryMonth { get; set; }

    [Display(Name = "Salary Year")]
    public int? SalaryYear { get; set; }

    [Required]
    public string Reason { get; set; } = string.Empty;

    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected

    [Display(Name = "Admin Remark")]
    public string? AdminRemark { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public string? NotificationStatus { get; set; }

    public DateTime? NotificationSentAt { get; set; }

    public string? NotificationError { get; set; }
}
