using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Models;
using System.Text;

namespace SSNEmployeeRequestPortal.Pages.Admin;

[Authorize(Roles = "Admin")]
public class ActivitiesModel : PageModel
{
    private readonly AppDb _db;

    public ActivitiesModel(AppDb db)
    {
        _db = db;
    }

    [BindProperty]
    public EmployeeActivity Input { get; set; } = new() { ActivityDate = DateTime.Today.ToString("yyyy-MM-dd"), Category = "General Work", HoursSpent = 8.0, Status = "Completed" };

    [BindProperty]
    public IFormFile? ImportFile { get; set; }

    public List<EmployeeActivity> Activities { get; set; } = new();
    public string? EmployeeIdFilter { get; set; }
    public string? Message { get; set; }
    public string? ErrorMessage { get; set; }

    public void OnGet(string? employeeId, string? message = null, string? error = null)
    {
        EmployeeIdFilter = employeeId;
        Message = message;
        ErrorMessage = error;
        Activities = _db.GetEmployeeActivities(employeeId);
    }

    public IActionResult OnPostAdd()
    {
        if (string.IsNullOrWhiteSpace(Input.EmployeeId) || string.IsNullOrWhiteSpace(Input.ActivityDate) || string.IsNullOrWhiteSpace(Input.Description))
        {
            ErrorMessage = "Employee ID, Date, and Activity Description are required.";
            Activities = _db.GetEmployeeActivities();
            return Page();
        }

        if (string.IsNullOrWhiteSpace(Input.EmployeeName))
        {
            Input.EmployeeName = "Employee " + Input.EmployeeId;
        }

        _db.AddEmployeeActivity(Input);
        return RedirectToPage("/Admin/Activities", new { message = "Employee activity logged successfully." });
    }

    public async Task<IActionResult> OnPostImportAsync()
    {
        if (ImportFile == null || ImportFile.Length == 0)
        {
            return RedirectToPage("/Admin/Activities", new { error = "Please select a valid CSV/Excel file to import." });
        }

        int count = 0;
        try
        {
            using var stream = ImportFile.OpenReadStream();
            using var reader = new StreamReader(stream, Encoding.UTF8);

            string? headerLine = await reader.ReadLineAsync();
            string? line;
            while ((line = await reader.ReadLineAsync()) != null)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = ParseCsvLine(line);
                if (parts.Count >= 3)
                {
                    string empId = parts[0].Trim();
                    string empName = parts.Count > 1 ? parts[1].Trim() : "Employee " + empId;
                    string dateStr = parts.Count > 2 ? parts[2].Trim() : DateTime.Today.ToString("yyyy-MM-dd");
                    string cat = parts.Count > 3 ? parts[3].Trim() : "General Work";
                    string desc = parts.Count > 4 ? parts[4].Trim() : "";
                    double hours = parts.Count > 5 && double.TryParse(parts[5].Trim(), out var h) ? h : 8.0;
                    string status = parts.Count > 6 ? parts[6].Trim() : "Completed";

                    if (!string.IsNullOrWhiteSpace(empId) && !string.IsNullOrWhiteSpace(desc))
                    {
                        _db.AddEmployeeActivity(new EmployeeActivity
                        {
                            EmployeeId = empId,
                            EmployeeName = string.IsNullOrWhiteSpace(empName) ? "Employee " + empId : empName,
                            ActivityDate = dateStr,
                            Category = string.IsNullOrWhiteSpace(cat) ? "General Work" : cat,
                            Description = desc,
                            HoursSpent = hours,
                            Status = string.IsNullOrWhiteSpace(status) ? "Completed" : status
                        });
                        count++;
                    }
                }
            }
            return RedirectToPage("/Admin/Activities", new { message = $"Successfully imported {count} employee activity records." });
        }
        catch (Exception ex)
        {
            return RedirectToPage("/Admin/Activities", new { error = $"Import failed: {ex.Message}" });
        }
    }

    public IActionResult OnPostDelete(int id)
    {
        _db.DeleteEmployeeActivity(id);
        return RedirectToPage("/Admin/Activities", new { message = "Activity record deleted." });
    }

    public IActionResult OnPostClear()
    {
        _db.ClearEmployeeActivities();
        return RedirectToPage("/Admin/Activities", new { message = "All activity records cleared." });
    }

    private static List<string> ParseCsvLine(string line)
    {
        var result = new List<string>();
        bool inQuotes = false;
        var current = new StringBuilder();

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }
        result.Add(current.ToString());
        return result;
    }
}
