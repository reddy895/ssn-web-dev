using System.ComponentModel.DataAnnotations;

namespace SSNEmployeeRequestPortal.Models;

public class SalarySlip
{
    public long Id { get; set; }

    [Required, Display(Name = "Employee Name")]
    public string EmployeeName { get; set; } = string.Empty;

    [Required, Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    public string? Department { get; set; }

    [Range(1, 12), Display(Name = "Salary Month")]
    public int Month { get; set; }

    [Range(2000, 2100), Display(Name = "Salary Year")]
    public int Year { get; set; }

    public string OriginalFileName { get; set; } = string.Empty;
    public string StoredFileName { get; set; } = string.Empty;
    public string? AdminRemark { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
}
