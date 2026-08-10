namespace SSNEmployeeRequestPortal.Services;

public class PayrollOptions
{
    public decimal StandardDailyHours { get; set; } = 8m;
    public decimal OtMultiplier { get; set; } = 2m;
    public bool AutoPaySundays { get; set; } = true;
}
