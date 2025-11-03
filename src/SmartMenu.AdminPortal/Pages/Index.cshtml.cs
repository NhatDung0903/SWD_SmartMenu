using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartMenu.AdminPortal.Services;

namespace SmartMenu.AdminPortal.Pages;

public class IndexModel : PageModel
{
    private readonly IAccessTokenStore _tokenStore;

    public IndexModel(IAccessTokenStore tokenStore)
    {
        _tokenStore = tokenStore;
    }

    public IActionResult OnGet()
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        return RedirectToPage("/Templates/Index");
    }
}
