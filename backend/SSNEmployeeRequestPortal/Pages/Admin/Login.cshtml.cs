using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SSNEmployeeRequestPortal.Pages.Admin;

public class LoginModel : PageModel
{
    public IActionResult OnGet()
    {
        return RedirectToPage("/Login", new { mode = "Admin" });
    }
}
