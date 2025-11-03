using System;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.Services;
using SmartMenu.AdminPortal.ViewModels;

namespace SmartMenu.AdminPortal.Pages.Templates;

public sealed class EditModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<EditModel> _logger;
    private readonly IAccessTokenStore _tokenStore;

    [BindProperty]
    public TemplateEditorInput Input { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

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
        var template = await client.GetFromJsonAsync<TemplateViewModel>($"api/templates/{Id}");
        if (template is null)
        {
            return RedirectToPage("Index");
        }

        Input = new TemplateEditorInput
        {
            Name = template.Name,
            LayoutJson = template.LayoutJson,
            MetadataJson = template.MetadataJson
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
        var response = await client.PutAsJsonAsync($"api/templates/{Id}", Input);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Update template {TemplateId} failed with status {Status}", Id, response.StatusCode);
            ModelState.AddModelError(string.Empty, "Không thể cập nhật mẫu. Vui lòng thử lại.");
            return Page();
        }

        return RedirectToPage("Index");
    }
}
