namespace SSNEmployeeRequestPortal.Models;

public class RequestSummary
{
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Approved { get; set; }
    public int Rejected { get; set; }
    public int Leave { get; set; }
    public int OT { get; set; }
    public int Meal { get; set; }
    public int SalarySlip { get; set; }
}
