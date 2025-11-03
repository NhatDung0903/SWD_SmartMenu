using System;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.Services;
using SmartMenu.AdminPortal.ViewModels;

namespace SmartMenu.AdminPortal.Pages.Playlists;

public sealed class EditModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<EditModel> _logger;
    private readonly IAccessTokenStore _tokenStore;

    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public PlaylistRequestInput Input { get; set; } = new();

    public EditModel(IHttpClientFactory clientFactory, ILogger<EditModel> logger, IAccessTokenStore tokenStore)
    {
        _clientFactory = clientFactory;
        _logger = logger;
        _tokenStore = tokenStore;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        var playlist = await client.GetFromJsonAsync<PlaylistDetailViewModel>($"api/playlists/{Id}");
        if (playlist is null)
        {
            return RedirectToPage("Index");
        }

        Input = new PlaylistRequestInput
        {
            Name = playlist.Name,
            Description = playlist.Description
        };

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
        var response = await client.PutAsJsonAsync($"api/playlists/{Id}", Input);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to update playlist {PlaylistId}. Status: {Status}", Id, response.StatusCode);
            ModelState.AddModelError(string.Empty, "Không thể cập nhật danh sách phát. Vui lòng thử lại.");
            return Page();
        }

        return RedirectToPage("Index");
    }
}
