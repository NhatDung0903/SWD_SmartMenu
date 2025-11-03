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

public sealed class InstancesModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<InstancesModel> _logger;
    private readonly IAccessTokenStore _tokenStore;

    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    public TemplateViewModel? Template { get; private set; }

    public IList<TemplateInstanceViewModel> Instances { get; private set; } = new List<TemplateInstanceViewModel>();

    [BindProperty]
    public TemplateInstanceEditorInput Input { get; set; } = new();

    public TemplatePreviewViewModel? Preview { get; private set; }

    public InstancesModel(IHttpClientFactory clientFactory, ILogger<InstancesModel> logger, IAccessTokenStore tokenStore)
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

        await LoadTemplateAsync();
        return Template is null ? RedirectToPage("Index") : Page();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        if (!ModelState.IsValid)
        {
            await LoadTemplateAsync();
            return Page();
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        var response = await client.PostAsJsonAsync($"api/templates/{Id}/instances", Input);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Create template instance failed for template {TemplateId} with status {Status}", Id, response.StatusCode);
            ModelState.AddModelError(string.Empty, "Không thể tạo phiên bản. Vui lòng thử lại.");
        }

        await LoadTemplateAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostPreviewAsync(Guid previewInstanceId)
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        await LoadTemplateAsync();
        var client = _clientFactory.CreateClient("SmartMenuApi");
        try
        {
            Preview = await client.GetFromJsonAsync<TemplatePreviewViewModel>($"api/templates/instances/{previewInstanceId}/preview");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch preview for instance {InstanceId}", previewInstanceId);
            ModelState.AddModelError(string.Empty, "Không thể tải bản xem trước. Vui lòng thử lại.");
        }

        return Page();
    }

    private async Task LoadTemplateAsync()
    {
        var client = _clientFactory.CreateClient("SmartMenuApi");
        Template = await client.GetFromJsonAsync<TemplateViewModel>($"api/templates/{Id}");
        Instances = await client.GetFromJsonAsync<IList<TemplateInstanceViewModel>>($"api/templates/{Id}/instances") ?? new List<TemplateInstanceViewModel>();
    }
}
