using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Models;
using System.Globalization;
using System.Text;

namespace SSNEmployeeRequestPortal.Pages.Admin;

[Authorize(Roles = "Admin")]
public class AttendanceModel : PageModel
{
    private readonly AppDb _db;

    public AttendanceModel(AppDb db)
    {
        _db = db;
    }

    [BindProperty]
    public AttendanceRecord Input { get; set; } = new() { AttendanceDate = DateTime.Today, Status = "Present", Source = "Manual" };

    [BindProperty]
    public IFormFile? ImportFile { get; set; }

    public List<AttendanceRecord> Records { get; set; } = new();
    public int Month { get; set; }
    public int Year { get; set; }
    public string? EmployeeId { get; set; }
    public string? Message { get; set; }

    public async Task OnGetAsync(int? month, int? year, string? employeeId, string? message = null)
    {
        Month = month is >= 1 and <= 12 ? month.Value : DateTime.Now.Month;
        Year = year is >= 2000 and <= 2100 ? year.Value : DateTime.Now.Year;
        EmployeeId = employeeId;
        Message = message;
        Records = await _db.GetAttendanceAsync(Month, Year, employeeId);
    }

    public async Task<IActionResult> OnPostAddAsync()
    {
        if (!ModelState.IsValid)
        {
            Records = await _db.GetAttendanceAsync(DateTime.Now.Month, DateTime.Now.Year);
            return Page();
        }

        Input.Source = "Manual";
        if (Input.WorkHours <= 0) Input.WorkHours = CalculateWorkHours(Input.InTime, Input.OutTime);
        var employee = await _db.GetEmployeeAsync(Input.EmployeeId);
        if (employee is not null && string.IsNullOrWhiteSpace(Input.EmployeeName))
        {
            Input.EmployeeName = employee.EmployeeName;
        }
        await _db.UpsertAttendanceAsync(Input);
        return RedirectToPage("/Admin/Attendance", new { month = Input.AttendanceDate.Month, year = Input.AttendanceDate.Year, employeeId = Input.EmployeeId, message = "Attendance saved." });
    }

    public async Task<IActionResult> OnPostDeleteAsync(long id, int month, int year, string? employeeId)
    {
        await _db.DeleteAttendanceAsync(id);
        return RedirectToPage("/Admin/Attendance", new { month, year, employeeId, message = "Attendance deleted." });
    }

    public IActionResult OnGetTemplate()
    {
        var csv = "EmployeeId,EmployeeName,Date,InTime,OutTime,WorkHours,OTHours,Status,DeviceId,Remarks\n" +
                  "13,Ambarish,2026-05-01,09:30,18:30,8.00,0.00,Present,,Team Office import sample\n";
        return File(Encoding.UTF8.GetBytes(csv), "text/csv", "teamoffice_attendance_import_template.csv");
    }

    public async Task<IActionResult> OnPostImportAsync(int importMonth, int importYear)
    {
        if (ImportFile is null || ImportFile.Length == 0)
        {
            return RedirectToPage("/Admin/Attendance", new { month = importMonth, year = importYear, message = "Please select Team Office/eTimeOffice CSV file." });
        }

        var imported = 0;
        var errors = new List<string>();
        var employees = await _db.GetEmployeesAsync(true);
        using var reader = new StreamReader(ImportFile.OpenReadStream());
        var headerLine = await reader.ReadLineAsync();
        if (headerLine is null) return RedirectToPage("/Admin/Attendance", new { month = importMonth, year = importYear, message = "CSV file is empty." });

        var delimiter = DetectDelimiter(headerLine);
        var headers = SplitCsvLine(headerLine, delimiter).Select((h, i) => new { Name = NormalizeHeader(h), Index = i })
            .GroupBy(x => x.Name).ToDictionary(g => g.Key, g => g.First().Index);

        string? line;
        var lineNo = 1;
        while ((line = await reader.ReadLineAsync()) is not null)
        {
            lineNo++;
            if (string.IsNullOrWhiteSpace(line)) continue;
            var cols = SplitCsvLine(line, delimiter);
            try
            {
                var date = ParseDate(Get(cols, headers, "date", "attendancedate", "punchdate", "logdate"));
                if (date is null)
                {
                    errors.Add($"Line {lineNo}: Date missing/invalid.");
                    continue;
                }
                if (importMonth is >= 1 and <= 12 && importYear is >= 2000 and <= 2100 && (date.Value.Month != importMonth || date.Value.Year != importYear))
                {
                    continue;
                }

                var statusRaw = Get(cols, headers, "status", "attendancestatus", "daystatus", "presentabsent", "attendance");
                var item = new AttendanceRecord
                {
                    EmployeeId = Get(cols, headers, "employeeid", "empid", "empcode", "employeecode", "employee code", "userid", "usercode", "cardno", "enrollno"),
                    EmployeeName = Get(cols, headers, "employeename", "employee", "name", "username"),
                    AttendanceDate = date.Value.Date,
                    InTime = Get(cols, headers, "intime", "in", "firstin", "checkin", "punchin", "timein"),
                    OutTime = Get(cols, headers, "outtime", "out", "lastout", "checkout", "punchout", "timeout"),
                    WorkHours = ParseDuration(Get(cols, headers, "workhours", "workinghours", "duration", "totalhours", "workinghrs")),
                    OtHours = ParseDuration(Get(cols, headers, "othours", "overtime", "ot", "extrahours")),
                    Status = NormalizeStatus(statusRaw),
                    Source = "TeamOfficeCSV",
                    DeviceId = Get(cols, headers, "deviceid", "device", "machine"),
                    Remarks = Get(cols, headers, "remarks", "remark")
                };

                if (item.WorkHours <= 0) item.WorkHours = CalculateWorkHours(item.InTime, item.OutTime);
                if (string.IsNullOrWhiteSpace(statusRaw)) item.Status = item.WorkHours > 0 ? "Present" : "Absent";

                var matchedEmployee = ResolveEmployee(employees, item.EmployeeId, item.EmployeeName);
                if (matchedEmployee is not null)
                {
                    item.EmployeeId = matchedEmployee.EmployeeId;
                    item.EmployeeName = matchedEmployee.EmployeeName;
                }

                if (string.IsNullOrWhiteSpace(item.EmployeeId))
                {
                    errors.Add($"Line {lineNo}: EmployeeId/EmpCode missing and employee name could not be matched with Employee Master.");
                    continue;
                }

                await _db.UpsertAttendanceAsync(item);
                imported++;
            }
            catch (Exception ex)
            {
                errors.Add($"Line {lineNo}: {ex.Message}");
            }
        }

        var msg = $"Imported/updated {imported} Team Office attendance rows." + (errors.Count > 0 ? " Errors: " + string.Join(" | ", errors.Take(5)) : string.Empty);
        return RedirectToPage("/Admin/Attendance", new { month = importMonth, year = importYear, message = msg });
    }

    private static EmployeeProfile? ResolveEmployee(List<EmployeeProfile> employees, string? employeeId, string? employeeName)
    {
        if (!string.IsNullOrWhiteSpace(employeeId))
        {
            var byId = employees.FirstOrDefault(e => string.Equals(e.EmployeeId.Trim(), employeeId.Trim(), StringComparison.OrdinalIgnoreCase));
            if (byId is not null) return byId;
        }

        if (!string.IsNullOrWhiteSpace(employeeName))
        {
            var normalized = NormalizeHeader(employeeName);
            return employees.FirstOrDefault(e => NormalizeHeader(e.EmployeeName) == normalized);
        }

        return null;
    }

    private static string NormalizeStatus(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "Present";
        var s = value.Trim().Replace(" ", string.Empty).Replace("_", string.Empty).ToLowerInvariant();
        return s switch
        {
            "p" or "present" => "Present",
            "a" or "absent" => "Absent",
            "half" or "halfday" or "hd" => "HalfDay",
            "leave" or "paidleave" or "cl" or "sl" or "pl" => "PaidLeave",
            "wo" or "weekoff" or "weeklyoff" => "WeekOff",
            "holiday" or "ph" => "Holiday",
            _ => value.Trim()
        };
    }

    private static string Get(List<string> cols, Dictionary<string, int> headers, params string[] names)
    {
        foreach (var name in names)
        {
            var key = NormalizeHeader(name);
            if (headers.TryGetValue(key, out var index) && index >= 0 && index < cols.Count) return cols[index].Trim();
        }
        return string.Empty;
    }

    private static string NormalizeHeader(string value) => new string(value.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

    private static DateTime? ParseDate(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        string[] formats = { "yyyy-MM-dd", "dd-MM-yyyy", "dd/MM/yyyy", "MM/dd/yyyy", "yyyy/MM/dd" };
        if (DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var exact)) return exact;
        return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;
    }

    private static decimal ParseDuration(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return 0m;
        value = value.Trim();
        if (value.Contains(':'))
        {
            var parts = value.Split(':');
            if (decimal.TryParse(parts[0], out var h))
            {
                var m = parts.Length > 1 && decimal.TryParse(parts[1], out var mm) ? mm : 0m;
                return Math.Round(h + (m / 60m), 2);
            }
        }
        return decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0m;
    }

    private static decimal CalculateWorkHours(string? inTime, string? outTime)
    {
        if (TimeSpan.TryParse(inTime, out var start) && TimeSpan.TryParse(outTime, out var end))
        {
            if (end < start) end = end.Add(TimeSpan.FromDays(1));
            return Math.Round((decimal)(end - start).TotalHours, 2);
        }
        return 0m;
    }

    private static char DetectDelimiter(string line)
    {
        var candidates = new[] { ',', '\t', ';', '|' };
        return candidates.OrderByDescending(c => line.Count(ch => ch == c)).First();
    }

    private static List<string> SplitCsvLine(string line, char delimiter = ',')
    {
        var result = new List<string>();
        var sb = new StringBuilder();
        var inQuotes = false;
        for (var i = 0; i < line.Length; i++)
        {
            var c = line[i];
            if (c == '"')
            {
                if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                {
                    sb.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == delimiter && !inQuotes)
            {
                result.Add(sb.ToString());
                sb.Clear();
            }
            else
            {
                sb.Append(c);
            }
        }
        result.Add(sb.ToString());
        return result;
    }
}
