using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SSNEmployeeRequestPortal.Pages;

public class SuccessModel : PageModel
{
    public long Id { get; set; }

    public void OnGet(long id)
    {
        Id = id;
    }
}
