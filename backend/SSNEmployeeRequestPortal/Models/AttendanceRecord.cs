using System.ComponentModel.DataAnnotations;

namespace SSNEmployeeRequestPortal.Models;

public class AttendanceRecord
{
    public long Id { get; set; }

    [Required, Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    [Display(Name = "Employee Name")]
    public string? EmployeeName { get; set; }

    [Required, Display(Name = "Attendance Date")]
    public DateTime AttendanceDate { get; set; } = DateTime.Today;

    [Display(Name = "In Time")]
    public string? InTime { get; set; }

    [Display(Name = "Out Time")]
    public string? OutTime { get; set; }

    [Range(0, 24), Display(Name = "Work Hours")]
    public decimal WorkHours { get; set; }

    [Range(0, 24), Display(Name = "OT Hours")]
    public decimal OtHours { get; set; }

    [Required]
    public string Status { get; set; } = "Present"; // Present, Absent, HalfDay, PaidLeave, WeekOff, Holiday

    public string Source { get; set; } = "Manual"; // Manual, TeamOfficeCSV, API
    public string? DeviceId { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
