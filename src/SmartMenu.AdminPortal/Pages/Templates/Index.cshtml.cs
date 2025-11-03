using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.Services;
using SmartMenu.AdminPortal.ViewModels;

namespace SmartMenu.AdminPortal.Pages.Templates;

public sealed class IndexModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<IndexModel> _logger;
    private readonly IAccessTokenStore _tokenStore;

    public IList<TemplateViewModel> Templates { get; private set; } = new List<TemplateViewModel>();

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

        Templates = await FetchTemplatesAsync() ?? new List<TemplateViewModel>();
        return Page();
    }

    public async Task<IActionResult> OnPostArchiveAsync(Guid id)
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        var response = await client.PostAsync($"api/templates/{id}/archive", null);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Archive template {TemplateId} failed with status {Status}", id, response.StatusCode);
            ModelState.AddModelError(string.Empty, "Failed to archive template.");
        }

        Templates = await FetchTemplatesAsync() ?? new List<TemplateViewModel>();
        return Page();
    }

    private async Task<IList<TemplateViewModel>?> FetchTemplatesAsync()
    {
        var client = _clientFactory.CreateClient("SmartMenuApi");
        try
        {
            return await client.GetFromJsonAsync<IList<TemplateViewModel>>("api/templates");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load templates");
            return null;
        }
    }
}
