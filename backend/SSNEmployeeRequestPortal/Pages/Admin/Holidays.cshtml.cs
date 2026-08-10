using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Models;
using System.Text;

namespace SSNEmployeeRequestPortal.Pages.Admin;

[Authorize(Roles = "Admin")]
public class HolidaysModel : PageModel
{
    private readonly AppDb _db;

    public HolidaysModel(AppDb db)
    {
        _db = db;
    }

    [BindProperty]
    public Holiday Input { get; set; } = new() { HolidayDate = DateTime.Today.ToString("yyyy-MM-dd"), Type = "Public" };

    [BindProperty]
    public IFormFile? ImportFile { get; set; }

    public List<Holiday> Holidays { get; set; } = new();
    public string? Message { get; set; }
    public string? ErrorMessage { get; set; }

    public void OnGet(string? message = null, string? error = null)
    {
        Message = message;
        ErrorMessage = error;
        Holidays = _db.GetHolidays();
    }

    public IActionResult OnPostAdd()
    {
        if (string.IsNullOrWhiteSpace(Input.Title) || string.IsNullOrWhiteSpace(Input.HolidayDate))
        {
            ErrorMessage = "Holiday Title and Date are required.";
            Holidays = _db.GetHolidays();
            return Page();
        }

        if (DateTime.TryParse(Input.HolidayDate, out var dt) && string.IsNullOrWhiteSpace(Input.DayOfWeek))
        {
            Input.DayOfWeek = dt.DayOfWeek.ToString();
        }

        _db.AddHoliday(Input);
        return RedirectToPage("/Admin/Holidays", new { message = "Holiday record added successfully." });
    }

    public async Task<IActionResult> OnPostImportAsync()
    {
        if (ImportFile == null || ImportFile.Length == 0)
        {
            return RedirectToPage("/Admin/Holidays", new { error = "Please select a valid CSV/Excel file to import." });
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
                if (parts.Count >= 2)
                {
                    string title = parts[0].Trim();
                    string dateStr = parts[1].Trim();
                    string day = parts.Count > 2 ? parts[2].Trim() : "";
                    string type = parts.Count > 3 ? parts[3].Trim() : "Public";
                    string desc = parts.Count > 4 ? parts[4].Trim() : "";
                    bool isOpt = parts.Count > 5 && (parts[5].Trim().Equals("Yes", StringComparison.OrdinalIgnoreCase) || parts[5].Trim() == "1" || parts[5].Trim().Equals("True", StringComparison.OrdinalIgnoreCase));

                    if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(dateStr))
                    {
                        if (DateTime.TryParse(dateStr, out var dt) && string.IsNullOrWhiteSpace(day))
                        {
                            day = dt.DayOfWeek.ToString();
                        }
                        _db.AddHoliday(new Holiday
                        {
                            Title = title,
                            HolidayDate = dateStr,
                            DayOfWeek = day,
                            Type = string.IsNullOrWhiteSpace(type) ? "Public" : type,
                            Description = desc,
                            IsOptional = isOpt
                        });
                        count++;
                    }
                }
            }
            return RedirectToPage("/Admin/Holidays", new { message = $"Successfully imported {count} holiday records from file." });
        }
        catch (Exception ex)
        {
            return RedirectToPage("/Admin/Holidays", new { error = $"Import failed: {ex.Message}" });
        }
    }

    public IActionResult OnPostDelete(int id)
    {
        _db.DeleteHoliday(id);
        return RedirectToPage("/Admin/Holidays", new { message = "Holiday record deleted." });
    }

    public IActionResult OnPostClear()
    {
        _db.ClearHolidays();
        return RedirectToPage("/Admin/Holidays", new { message = "All holiday records cleared." });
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
