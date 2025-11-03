using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.Services;
using SmartMenu.AdminPortal.ViewModels;

namespace SmartMenu.AdminPortal.Pages.Templates;

public sealed class CreateModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<CreateModel> _logger;
    private readonly IAccessTokenStore _tokenStore;

    [BindProperty]
    public TemplateEditorInput Input { get; set; } = new();

    public CreateModel(IHttpClientFactory clientFactory, ILogger<CreateModel> logger, IAccessTokenStore tokenStore)
    {
        _clientFactory = clientFactory;
        _logger = logger;
        _tokenStore = tokenStore;
    }

    public IActionResult OnGet()
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        var response = await client.PostAsJsonAsync("api/templates", Input);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to create template. Status: {Status}", response.StatusCode);
            ModelState.AddModelError(string.Empty, "Không thể tạo mẫu mới. Vui lòng thử lại.");
            return Page();
        }

        return RedirectToPage("Index");
    }
}
