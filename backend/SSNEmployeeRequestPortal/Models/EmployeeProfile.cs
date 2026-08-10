using System.ComponentModel.DataAnnotations;

namespace SSNEmployeeRequestPortal.Models;

public class EmployeeProfile
{
    public long Id { get; set; }

    [Required, Display(Name = "Employee ID")]
    public string EmployeeId { get; set; } = string.Empty;

    [Required, Display(Name = "Employee Name")]
    public string EmployeeName { get; set; } = string.Empty;

    public string? Department { get; set; }
    public string? Designation { get; set; }

    [Display(Name = "Mobile Number")]
    public string? Mobile { get; set; }

    public string? Email { get; set; }

    [Display(Name = "Login Password")]
    public string? LoginPassword { get; set; } = "1234";

    [Display(Name = "Joining Date")]
    public DateTime? JoinDate { get; set; }

    [Display(Name = "Employment Type")]
    public string EmploymentType { get; set; } = "Full Time";

    public string Location { get; set; } = "Karnataka";

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    [Range(0, 10000000), Display(Name = "Monthly Gross Salary")]
    public decimal MonthlyGrossSalary { get; set; }

    [Range(0, 10000000), Display(Name = "Basic")]
    public decimal BasicSalary { get; set; }

    [Range(0, 10000000), Display(Name = "HRA")]
    public decimal Hra { get; set; }

    [Range(0, 10000000), Display(Name = "Conveyance Allowance")]
    public decimal ConveyanceAllowance { get; set; }

    [Range(0, 10000000), Display(Name = "Medical Allowance")]
    public decimal MedicalAllowance { get; set; }

    [Range(0, 10000000), Display(Name = "Special Allowance")]
    public decimal SpecialAllowance { get; set; }

    [Range(0, 10000000), Display(Name = "Other Allowance")]
    public decimal OtherAllowance { get; set; }

    [Range(0, 10000000), Display(Name = "Configured Karnataka Minimum Wage")]
    public decimal MinimumWageMonthly { get; set; }

    [Display(Name = "Professional Tax")]
    public bool ProfessionalTaxEnabled { get; set; } = true;

    [Display(Name = "PF Enabled")]
    public bool PfEnabled { get; set; } = false;

    [Display(Name = "ESI Enabled")]
    public bool EsiEnabled { get; set; } = false;

    [Range(0, 10000000), Display(Name = "TDS")]
    public decimal TdsAmount { get; set; }

    [Range(0, 10000000), Display(Name = "Other Deduction")]
    public decimal OtherDeduction { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public decimal FixedMonthlyEarnings => BasicSalary + Hra + ConveyanceAllowance + MedicalAllowance + SpecialAllowance + OtherAllowance;
}
