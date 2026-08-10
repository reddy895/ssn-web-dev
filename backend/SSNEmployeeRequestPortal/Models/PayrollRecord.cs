namespace SSNEmployeeRequestPortal.Models;

public class PayrollRecord
{
    public long Id { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }

    public int CalendarDays { get; set; }
    public decimal PresentDays { get; set; }
    public decimal PaidLeaveDays { get; set; }
    public decimal WeekOffDays { get; set; }
    public decimal HolidayDays { get; set; }
    public decimal HalfDays { get; set; }
    public decimal AbsentDays { get; set; }
    public decimal PayableDays { get; set; }
    public decimal OtHours { get; set; }

    public decimal MonthlyGrossSalary { get; set; }
    public decimal EarnedBasic { get; set; }
    public decimal EarnedHra { get; set; }
    public decimal EarnedConveyance { get; set; }
    public decimal EarnedMedical { get; set; }
    public decimal EarnedSpecial { get; set; }
    public decimal EarnedOther { get; set; }
    public decimal OtAmount { get; set; }
    public decimal GrossPay { get; set; }

    public decimal ProfessionalTax { get; set; }
    public decimal PfDeduction { get; set; }
    public decimal EsiDeduction { get; set; }
    public decimal TdsAmount { get; set; }
    public decimal OtherDeduction { get; set; }
    public decimal TotalDeduction { get; set; }
    public decimal NetPay { get; set; }

    public decimal MinimumWageMonthly { get; set; }
    public string ComplianceStatus { get; set; } = "OK";
    public string? Remarks { get; set; }
    public DateTime GeneratedAt { get; set; } = DateTime.UtcNow;

    public string MonthName => new DateTime(Year, Month, 1).ToString("MMMM yyyy");
}
