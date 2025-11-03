using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.Services;
using SmartMenu.AdminPortal.ViewModels;

namespace SmartMenu.AdminPortal.Pages.Auth;

public sealed class LoginModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly IAccessTokenStore _tokenStore;
    private readonly ILogger<LoginModel> _logger;

    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public string? ErrorMessage { get; private set; }

    public LoginModel(IHttpClientFactory clientFactory, IAccessTokenStore tokenStore, ILogger<LoginModel> logger)
    {
        _clientFactory = clientFactory;
        _tokenStore = tokenStore;
        _logger = logger;
    }

    public void OnGet()
    {
        _tokenStore.Clear();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        try
        {
            var response = await client.PostAsJsonAsync("api/auth/login", Input);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Login failed for {Email}. Status: {Status}", Input.Email, response.StatusCode);
                ErrorMessage = "Email hoặc mật khẩu chưa đúng.";
                return Page();
            }

            var payload = await response.Content.ReadFromJsonAsync<LoginResponsePayload>();
            if (payload is null || string.IsNullOrWhiteSpace(payload.AccessToken))
            {
                ErrorMessage = "Hệ thống không phản hồi như mong đợi. Vui lòng thử lại.";
                return Page();
            }

            _tokenStore.SetToken(payload.AccessToken);
            return RedirectToPage("/Templates/Index");
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Login request failed for {Email}", Input.Email);
            ErrorMessage = "Không thể kết nối tới máy chủ. Vui lòng kiểm tra lại cấu hình hoặc thử lại sau.";
            return Page();
        }
    }

    private sealed record LoginResponsePayload(string AccessToken);
}
