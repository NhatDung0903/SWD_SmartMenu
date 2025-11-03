using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using SmartMenu.AdminPortal.Services;

namespace SmartMenu.AdminPortal.Pages.Auth;

public sealed class LogoutModel : PageModel
{
    private readonly IAccessTokenStore _tokenStore;

    public LogoutModel(IAccessTokenStore tokenStore)
    {
        _tokenStore = tokenStore;
    }

    public IActionResult OnPost()
    {
        _tokenStore.Clear();
        return RedirectToPage("/Auth/Login");
    }
}
