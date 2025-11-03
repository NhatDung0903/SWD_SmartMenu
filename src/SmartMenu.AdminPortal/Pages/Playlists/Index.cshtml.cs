using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.Services;
using SmartMenu.AdminPortal.ViewModels;

namespace SmartMenu.AdminPortal.Pages.Playlists;

public sealed class IndexModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<IndexModel> _logger;
    private readonly IAccessTokenStore _tokenStore;

    public IList<PlaylistViewModel> Playlists { get; private set; } = new List<PlaylistViewModel>();

    public IndexModel(IHttpClientFactory clientFactory, ILogger<IndexModel> logger, IAccessTokenStore tokenStore)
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

        await LoadAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostStatusAsync(Guid playlistId, string status)
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        var response = await client.PostAsJsonAsync($"api/playlists/{playlistId}/status", new { Status = status });
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to change playlist {PlaylistId} status. Status: {Status}", playlistId, response.StatusCode);
            ModelState.AddModelError(string.Empty, "Không thể thay đổi trạng thái. Vui lòng thử lại.");
        }

        await LoadAsync();
        return Page();
    }

    private async Task LoadAsync()
    {
        var client = _clientFactory.CreateClient("SmartMenuApi");
        try
        {
            Playlists = await client.GetFromJsonAsync<IList<PlaylistViewModel>>("api/playlists") ?? new List<PlaylistViewModel>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load playlists");
            Playlists = new List<PlaylistViewModel>();
        }
    }
}
