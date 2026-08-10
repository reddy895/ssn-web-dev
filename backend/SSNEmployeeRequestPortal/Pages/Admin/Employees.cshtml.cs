using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using SSNEmployeeRequestPortal.Models;
using SSNEmployeeRequestPortal.Services;
using System.Globalization;
using System.Text;

namespace SSNEmployeeRequestPortal.Pages.Admin;

[Authorize(Roles = "Admin")]
public class EmployeesModel : PageModel
{
    private readonly AppDb _db;
    private readonly PayrollCalculator _calculator;

    public EmployeesModel(AppDb db, PayrollCalculator calculator)
    {
        _db = db;
        _calculator = calculator;
    }

    [BindProperty]
    public EmployeeProfile Input { get; set; } = new() { IsActive = true, ProfessionalTaxEnabled = true };

    [BindProperty]
    public IFormFile? ImportFile { get; set; }

    public List<EmployeeProfile> Employees { get; set; } = new();
    public string? Search { get; set; }
    public bool IncludeInactive { get; set; }
    public string? Message { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync(string? search, bool includeInactive = false, string? editEmployeeId = null, string? message = null)
    {
        Search = search;
        IncludeInactive = includeInactive;
        Message = message;
        if (!string.IsNullOrWhiteSpace(editEmployeeId))
        {
            Input = await _db.GetEmployeeAsync(editEmployeeId) ?? new EmployeeProfile { IsActive = true, ProfessionalTaxEnabled = true };
        }
        Employees = await _db.GetEmployeesAsync(includeInactive, search);
    }

    public async Task<IActionResult> OnPostSaveAsync()
    {
        if (!ModelState.IsValid)
        {
            ErrorMessage = "Please check employee details.";
            Employees = await _db.GetEmployeesAsync(true);
            return Page();
        }

        Input.PfEnabled = false;
        Input.EsiEnabled = false;
        if (Input.MonthlyGrossSalary <= 0 && Input.FixedMonthlyEarnings > 0)
        {
            Input.MonthlyGrossSalary = Input.FixedMonthlyEarnings;
        }
        Input = _calculator.NormalizeStructure(Input);
        await _db.UpsertEmployeeAsync(Input);
        return RedirectToPage("/Admin/Employees", new { message = "Employee master and salary structure saved." });
    }

    public async Task<IActionResult> OnPostToggleActiveAsync(string employeeId, bool active)
    {
        if (!string.IsNullOrWhiteSpace(employeeId))
        {
            await _db.SetEmployeeActiveAsync(employeeId, active);
        }
        return RedirectToPage("/Admin/Employees", new { message = active ? "Employee activated." : "Employee deactivated." });
    }

    public IActionResult OnGetTemplate()
    {
        var csv = "EmployeeId,EmployeeName,Department,Designation,Mobile,Email,JoinDate,MonthlyGrossSalary,BasicSalary,Hra,ConveyanceAllowance,MedicalAllowance,SpecialAllowance,OtherAllowance,MinimumWageMonthly,ProfessionalTaxEnabled,TdsAmount,OtherDeduction\n" +
                  "13,Ambarish,Operations,Team Member,,,,22000,,,,,,,,true,0,0\n" +
                  "31,Amit,Operations,Team Member,,,,15000,,,,,,,,true,0,0\n" +
                  "9,Anusya,Operations,Team Member,,,,26040,,,,,,,,true,0,0\n";
        return File(Encoding.UTF8.GetBytes(csv), "text/csv", "employee_salary_import_template.csv");
    }

    public IActionResult OnGetSsnSample()
    {
        var rows = new[]
        {
            "EmployeeId,EmployeeName,Department,Designation,MonthlyGrossSalary,BasicSalary,Hra,ConveyanceAllowance,MedicalAllowance,SpecialAllowance,OtherAllowance,ProfessionalTaxEnabled,PFEnabled,ESIEnabled",
            "13,Ambarish,Operations,Gis Analysis,22000,8800,3520,1600,1250,6830,0,TRUE,FALSE,FALSE",
            "31,Amit,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE",
            "9,Anusya,Operations,Gis Analysis,26040,10416,4166.4,1600,1250,8607.6,0,TRUE,FALSE,FALSE",
            "37,Ashwin D,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE",
            "35,Ashwini,Operations,Gis Analysis,20000,8000,3200,1600,1250,5950,0,TRUE,FALSE,FALSE",
            "12,Bhabhni,Operations,Gis Analysis,18000,7200,2880,1600,1250,5070,0,TRUE,FALSE,FALSE",
            "28,Gopika,Operations,Gis Analysis,18000,7200,2880,1600,1250,5070,0,TRUE,FALSE,FALSE",
            "14,Harish,Operations,Gis Analysis,23000,9200,3680,1600,1250,7270,0,TRUE,FALSE,FALSE",
            "33,Himanshu,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE",
            "15,Jeevithan,Operations,Gis Analysis,23000,9200,3680,1600,1250,7270,0,TRUE,FALSE,FALSE",
            "2,KANMANI,Operations,Gis Analysis,2128.3,851.32,340.53,936.45,0,0,0,TRUE,FALSE,FALSE",
            "3,KANNA,Operations,Gis Analysis,27221.7,10888.68,4355.47,1600,1250,9127.55,0,TRUE,FALSE,FALSE",
            "34,Kashi,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE",
            "4,Yashas,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE",
            "5,MANI,Operations,Gis Analysis,19758.75,7903.5,3161.4,1600,1250,5843.85,0,TRUE,FALSE,FALSE",
            "6,MANJUNATH M,Operations,Gis Analysis,22305,8922,3568.8,1600,1250,6964.2,0,TRUE,FALSE,FALSE",
            "7,NAGAMANI BK,Operations,Gis Analysis,0,0,0,0,0,0,0,FALSE,FALSE,FALSE",
            "8,NARAYAN,Operations,Gis Analysis,20592,8236.8,3294.72,1600,1250,6210.48,0,TRUE,FALSE,FALSE",
            "32,Peter,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE",
            "20,Poorni,Operations,Gis Analysis,21000,8400,3360,1600,1250,6390,0,TRUE,FALSE,FALSE",
            "1,Sampath,Management,Owner,0,0,0,0,0,0,0,FALSE,FALSE,FALSE",
            "19,Sandeep,Operations,Gis Analysis,20000,8000,3200,1600,1250,5950,0,TRUE,FALSE,FALSE",
            "30,Sebeshwar,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE",
            "40,Shagup,Operations,Gis Analysis,26000,10400,4160,1600,1250,8590,0,TRUE,FALSE,FALSE",
            "41,Shushanth,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE",
            "11,SRIKANTH,Operations,Gis Analysis,26208,10483.2,4193.28,1600,1250,8681.52,0,TRUE,FALSE,FALSE",
            "17,Sudhakar,Operations,Gis Analysis,16000,6400,2560,1600,1250,4190,0,TRUE,FALSE,FALSE",
            "22,Sushma,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE",
            "16,Aarthi,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE",
            "21,Ashmi,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE",
            "23,Sushil,Operations,Gis Analysis,15000,6000,2400,1600,1250,3750,0,TRUE,FALSE,FALSE"
        };
        return File(Encoding.UTF8.GetBytes(string.Join("\n", rows) + "\n"), "text/csv", "ssn_employee_salary_master_with_components.csv");
    }

    public async Task<IActionResult> OnPostSeedSampleAsync()
    {
        await _db.SeedDefaultEmployeesAsync(true);
        return RedirectToPage("/Admin/Employees", new { message = "Loaded/updated SSN employee salary master from attached CSV. Employee passwords remain 1234 unless changed by admin. PF/ESI kept disabled." });
    }

    public async Task<IActionResult> OnPostImportAsync()
    {
        if (ImportFile is null || ImportFile.Length == 0)
        {
            return RedirectToPage("/Admin/Employees", new { message = "Please select a CSV file." });
        }

        var imported = 0;
        var errors = new List<string>();
        using var reader = new StreamReader(ImportFile.OpenReadStream());
        var headerLine = await reader.ReadLineAsync();
        if (headerLine is null) return RedirectToPage("/Admin/Employees", new { message = "CSV file is empty." });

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
                var employee = new EmployeeProfile
                {
                    EmployeeId = Get(cols, headers, "employeeid", "empcode", "empid"),
                    EmployeeName = Get(cols, headers, "employeename", "name"),
                    Department = Get(cols, headers, "department"),
                    Designation = Get(cols, headers, "designation"),
                    Mobile = Get(cols, headers, "mobile", "mobilenumber", "phone"),
                    Email = Get(cols, headers, "email"),
                    JoinDate = ParseDate(Get(cols, headers, "joindate", "joiningdate")),
                    MonthlyGrossSalary = ParseDecimal(Get(cols, headers, "monthlygrosssalary", "gross", "grosssalary", "salary", "ctc", "monthlysalary")),
                    BasicSalary = ParseDecimal(Get(cols, headers, "basicsalary", "basic")),
                    Hra = ParseDecimal(Get(cols, headers, "hra")),
                    ConveyanceAllowance = ParseDecimal(Get(cols, headers, "conveyanceallowance", "conveyance", "transportallowance")),
                    MedicalAllowance = ParseDecimal(Get(cols, headers, "medicalallowance", "medical")),
                    SpecialAllowance = ParseDecimal(Get(cols, headers, "specialallowance", "special", "convspecialallowance", "comspecialallowance", "conveyancespecialallowance")),
                    OtherAllowance = ParseDecimal(Get(cols, headers, "otherallowance", "other")),
                    MinimumWageMonthly = ParseDecimal(Get(cols, headers, "minimumwagemonthly", "minimumwage")),
                    ProfessionalTaxEnabled = ParseBool(Get(cols, headers, "professionaltaxenabled", "pt"), true),
                    PfEnabled = false,
                    EsiEnabled = false,
                    TdsAmount = ParseDecimal(Get(cols, headers, "tdsamount", "tds")),
                    OtherDeduction = ParseDecimal(Get(cols, headers, "otherdeduction")),
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                if (string.IsNullOrWhiteSpace(employee.EmployeeId) || string.IsNullOrWhiteSpace(employee.EmployeeName))
                {
                    errors.Add($"Line {lineNo}: EmployeeId and EmployeeName are required.");
                    continue;
                }

                employee.PfEnabled = false;
                employee.EsiEnabled = false;
                if (employee.MonthlyGrossSalary <= 0 && employee.FixedMonthlyEarnings > 0)
                {
                    employee.MonthlyGrossSalary = employee.FixedMonthlyEarnings;
                }
                employee = _calculator.NormalizeStructure(employee);
                await _db.UpsertEmployeeAsync(employee);
                imported++;
            }
            catch (Exception ex)
            {
                errors.Add($"Line {lineNo}: {ex.Message}");
            }
        }

        var msg = $"Imported/updated {imported} employees." + (errors.Count > 0 ? " Errors: " + string.Join(" | ", errors.Take(5)) : string.Empty);
        return RedirectToPage("/Admin/Employees", new { message = msg });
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

    private static decimal ParseDecimal(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return 0m;
        value = value.Replace("₹", string.Empty).Replace(",", string.Empty).Trim();
        return decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0m;
    }

    private static DateTime? ParseDate(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        return DateTime.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.None, out var d) ? d : null;
    }

    private static bool ParseBool(string value, bool defaultValue)
    {
        if (string.IsNullOrWhiteSpace(value)) return defaultValue;
        return value.Trim().Equals("true", StringComparison.OrdinalIgnoreCase) || value.Trim().Equals("yes", StringComparison.OrdinalIgnoreCase) || value.Trim() == "1";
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
