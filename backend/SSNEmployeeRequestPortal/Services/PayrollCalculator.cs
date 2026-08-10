using SSNEmployeeRequestPortal.Models;

namespace SSNEmployeeRequestPortal.Services;

public class PayrollCalculator
{
    private readonly PayrollOptions _options;

    public PayrollCalculator(IConfiguration configuration)
    {
        _options = configuration.GetSection("Payroll").Get<PayrollOptions>() ?? new PayrollOptions();
    }

    public EmployeeProfile NormalizeStructure(EmployeeProfile employee)
    {
        if (employee.MonthlyGrossSalary <= 0) return employee;

        if (employee.BasicSalary <= 0 && employee.Hra <= 0 && employee.SpecialAllowance <= 0)
        {
            var gross = employee.MonthlyGrossSalary;
            employee.BasicSalary = Money(gross * 0.40m);
            employee.Hra = Money(employee.BasicSalary * 0.40m);

            var remaining = gross - employee.BasicSalary - employee.Hra;
            employee.ConveyanceAllowance = remaining > 1600m ? 1600m : Math.Max(0, Money(remaining));
            remaining -= employee.ConveyanceAllowance;
            employee.MedicalAllowance = remaining > 1250m ? 1250m : Math.Max(0, Money(remaining));
            remaining -= employee.MedicalAllowance;
            employee.SpecialAllowance = Math.Max(0, Money(remaining));
        }

        var componentTotal = employee.FixedMonthlyEarnings;
        if (componentTotal != employee.MonthlyGrossSalary && componentTotal > 0)
        {
            employee.SpecialAllowance += Money(employee.MonthlyGrossSalary - componentTotal);
            if (employee.SpecialAllowance < 0) employee.SpecialAllowance = 0;
        }

        return employee;
    }

    public PayrollRecord Calculate(EmployeeProfile employee, IReadOnlyCollection<AttendanceRecord> attendance, int month, int year, bool? autoPaySundaysOverride = null)
    {
        employee = NormalizeStructure(employee);
        var calendarDays = DateTime.DaysInMonth(year, month);
        var byDate = attendance
            .Where(a => a.AttendanceDate.Month == month && a.AttendanceDate.Year == year)
            .GroupBy(a => a.AttendanceDate.Date)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.CreatedAt).First());

        var present = 0m;
        var leave = 0m;
        var weekOff = 0m;
        var holiday = 0m;
        var half = 0m;
        var absent = 0m;
        var otHours = 0m;
        var autoPaySundays = autoPaySundaysOverride ?? _options.AutoPaySundays;

        for (var day = 1; day <= calendarDays; day++)
        {
            var date = new DateTime(year, month, day);
            if (byDate.TryGetValue(date, out var record))
            {
                var status = NormalizeStatus(record.Status);
                otHours += Math.Max(0, record.OtHours);
                switch (status)
                {
                    case "Present": present += 1m; break;
                    case "HalfDay": half += 1m; break;
                    case "PaidLeave": leave += 1m; break;
                    case "WeekOff": weekOff += 1m; break;
                    case "Holiday": holiday += 1m; break;
                    default: absent += 1m; break;
                }
            }
            else if (autoPaySundays && date.DayOfWeek == DayOfWeek.Sunday)
            {
                weekOff += 1m;
            }
            else
            {
                absent += 1m;
            }
        }

        var payableDays = present + leave + weekOff + holiday + (half * 0.5m);
        var factor = calendarDays <= 0 ? 0 : payableDays / calendarDays;
        var earnedBasic = Money(employee.BasicSalary * factor);
        var earnedHra = Money(employee.Hra * factor);
        var earnedConv = Money(employee.ConveyanceAllowance * factor);
        var earnedMedical = Money(employee.MedicalAllowance * factor);
        var earnedSpecial = Money(employee.SpecialAllowance * factor);
        var earnedOther = Money(employee.OtherAllowance * factor);

        var hourlyRate = _options.StandardDailyHours <= 0 || calendarDays <= 0 ? 0 : employee.MonthlyGrossSalary / calendarDays / _options.StandardDailyHours;
        var otAmount = Money(hourlyRate * otHours * _options.OtMultiplier);
        var grossPay = Money(earnedBasic + earnedHra + earnedConv + earnedMedical + earnedSpecial + earnedOther + otAmount);

        var professionalTax = employee.ProfessionalTaxEnabled && grossPay >= 25000m ? (month == 2 ? 300m : 200m) : 0m;
        var pf = employee.PfEnabled ? 0m : 0m;
        var esi = employee.EsiEnabled ? 0m : 0m;
        var totalDeduction = Money(professionalTax + pf + esi + employee.TdsAmount + employee.OtherDeduction);
        var netPay = Money(grossPay - totalDeduction);

        var compliance = "OK";
        var remarks = "PF and ESI are disabled as requested. Review applicability with your HR/compliance consultant before final payroll.";
        if (attendance.Count == 0)
        {
            compliance = "Attendance Missing";
            remarks = "No attendance records found for this employee/month. Import Team Office attendance before final payroll.";
        }
        else if (employee.MinimumWageMonthly > 0 && employee.MonthlyGrossSalary < employee.MinimumWageMonthly)
        {
            compliance = "Below Configured Minimum Wage";
            remarks = "Monthly gross is below the configured Karnataka minimum wage value in employee master.";
        }

        return new PayrollRecord
        {
            EmployeeId = employee.EmployeeId,
            EmployeeName = employee.EmployeeName,
            Department = employee.Department,
            Month = month,
            Year = year,
            CalendarDays = calendarDays,
            PresentDays = present,
            PaidLeaveDays = leave,
            WeekOffDays = weekOff,
            HolidayDays = holiday,
            HalfDays = half,
            AbsentDays = absent,
            PayableDays = Money(payableDays),
            OtHours = Money(otHours),
            MonthlyGrossSalary = Money(employee.MonthlyGrossSalary),
            EarnedBasic = earnedBasic,
            EarnedHra = earnedHra,
            EarnedConveyance = earnedConv,
            EarnedMedical = earnedMedical,
            EarnedSpecial = earnedSpecial,
            EarnedOther = earnedOther,
            OtAmount = otAmount,
            GrossPay = grossPay,
            ProfessionalTax = professionalTax,
            PfDeduction = pf,
            EsiDeduction = esi,
            TdsAmount = employee.TdsAmount,
            OtherDeduction = employee.OtherDeduction,
            TotalDeduction = totalDeduction,
            NetPay = netPay,
            MinimumWageMonthly = employee.MinimumWageMonthly,
            ComplianceStatus = compliance,
            Remarks = remarks,
            GeneratedAt = DateTime.UtcNow
        };
    }

    private static string NormalizeStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status)) return "Absent";
        var s = status.Trim().Replace(" ", string.Empty).Replace("_", string.Empty).ToLowerInvariant();
        return s switch
        {
            "p" or "present" => "Present",
            "half" or "halfday" or "hd" => "HalfDay",
            "leave" or "paidleave" or "cl" or "sl" or "pl" => "PaidLeave",
            "weekoff" or "wo" or "weeklyoff" or "sunday" => "WeekOff",
            "holiday" or "ph" => "Holiday",
            _ => "Absent"
        };
    }

    private static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
