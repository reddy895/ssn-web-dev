using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SSNEmployeeRequestPortal.Data;
using System.Text;

namespace SSNEmployeeRequestPortal.Pages.Admin;

[Authorize(Roles = "Admin")]
public class ExportModel : PageModel
{
    private readonly AppDb _db;

    public ExportModel(AppDb db)
    {
        _db = db;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        var csv = await _db.ExportCsvAsync();
        var fileName = $"employee_requests_{DateTime.Now:yyyyMMdd_HHmm}.csv";
        return File(Encoding.UTF8.GetBytes(csv), "text/csv", fileName);
    }
}
