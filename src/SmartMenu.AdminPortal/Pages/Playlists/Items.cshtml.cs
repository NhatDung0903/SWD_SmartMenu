using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.ViewModels;

namespace SmartMenu.AdminPortal.Pages.Playlists;

public sealed class ItemsModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<ItemsModel> _logger;

    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    public PlaylistDetailViewModel? Playlist { get; private set; }
    public IList<TemplateInstanceOption> InstanceOptions { get; private set; } = new List<TemplateInstanceOption>();

    [BindProperty]
    public PlaylistItemEditorInput Input { get; set; } = new();

    public ItemsModel(IHttpClientFactory clientFactory, ILogger<ItemsModel> logger)
    {
        _clientFactory = clientFactory;
        _logger = logger;
    }

    public async Task<IActionResult> OnGetAsync()
    {
        if (!await LoadAsync())
        {
            return RedirectToPage("Index");
        }

        if (Playlist is not null && !Input.Items.Any())
        {
            foreach (var item in Playlist.Items.OrderBy(i => i.Order))
            {
                Input.Items.Add(new PlaylistItemEditorRow
                {
                    TemplateInstanceId = item.TemplateInstanceId,
                    Order = item.Order,
                    DurationSeconds = item.DurationSeconds
                });
            }
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!await LoadAsync())
        {
            return RedirectToPage("Index");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        var response = await client.PutAsJsonAsync($"api/playlists/{Id}/items", Input);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to update playlist items for {PlaylistId}. Status: {Status}", Id, response.StatusCode);
            ModelState.AddModelError(string.Empty, "Không thể cập nhật nội dung. Vui lòng thử lại.");
            return Page();
        }

        TempData["PlaylistItemsUpdated"] = true;
        return RedirectToPage(new { id = Id });
    }

    private async Task<bool> LoadAsync()
    {
        var client = _clientFactory.CreateClient("SmartMenuApi");
        try
        {
            Playlist = await client.GetFromJsonAsync<PlaylistDetailViewModel>($"api/playlists/{Id}");
            if (Playlist is null)
            {
                return false;
            }

            var templates = await client.GetFromJsonAsync<IList<TemplateViewModel>>("api/templates") ?? new List<TemplateViewModel>();
            var options = new List<TemplateInstanceOption>();
            foreach (var template in templates)
            {
                if (!string.Equals(template.Status, "Archived", StringComparison.OrdinalIgnoreCase))
                {
                    var instances = await client.GetFromJsonAsync<IList<TemplateInstanceViewModel>>($"api/templates/{template.Id}/instances");
                    if (instances is null)
                    {
                        continue;
                    }

                    foreach (var instance in instances.Where(i => string.Equals(i.State, "Approved", StringComparison.OrdinalIgnoreCase)))
                    {
                        options.Add(new TemplateInstanceOption
                        {
                            TemplateId = template.Id,
                            TemplateName = template.Name,
                            InstanceId = instance.Id,
                            InstanceName = instance.Name,
                            Version = instance.Version
                        });
                    }
                }
            }

            InstanceOptions = options.OrderBy(o => o.TemplateName).ThenBy(o => o.InstanceName).ToList();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load playlist details");
            return false;
        }
    }
}
