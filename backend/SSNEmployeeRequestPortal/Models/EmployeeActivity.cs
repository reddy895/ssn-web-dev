namespace SSNEmployeeRequestPortal.Models;

public class EmployeeActivity
{
    public int Id { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string ActivityDate { get; set; } = string.Empty; // YYYY-MM-DD
    public string Category { get; set; } = "General Work"; // Project, Training, Client Support, Operations, General Work
    public string Description { get; set; } = string.Empty;
    public double HoursSpent { get; set; } = 8.0;
    public string Status { get; set; } = "Completed"; // Planned, In Progress, Completed, Under Review
    public string CreatedAt { get; set; } = DateTime.UtcNow.ToString("o");
}
