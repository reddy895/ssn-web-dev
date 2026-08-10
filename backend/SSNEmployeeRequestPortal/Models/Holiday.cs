namespace SSNEmployeeRequestPortal.Models;

public class Holiday
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string HolidayDate { get; set; } = string.Empty; // YYYY-MM-DD
    public string DayOfWeek { get; set; } = string.Empty;
    public string Type { get; set; } = "Public"; // Public, Company, Mandatory, Optional
    public string Description { get; set; } = string.Empty;
    public bool IsOptional { get; set; } = false;
    public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("o");
}
