using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.Services;
using SmartMenu.AdminPortal.ViewModels;

namespace SmartMenu.AdminPortal.Pages.Categories;

public sealed class IndexModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<IndexModel> _logger;
    private readonly IAccessTokenStore _tokenStore;

    public IList<CategoryViewModel> Categories { get; private set; } = new List<CategoryViewModel>();

    [BindProperty]
    public CategoryViewModel Input { get; set; } = new();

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

        Categories = await LoadCategoriesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostCreateAsync()
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        if (!ModelState.IsValid)
        {
            Categories = await LoadCategoriesAsync();
            return Page();
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        var response = await client.PostAsJsonAsync("api/categories", new { name = Input.Name });
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to create category. Status: {Status}", response.StatusCode);
            ModelState.AddModelError(string.Empty, "Không thể tạo danh mục. Vui lòng thử lại.");
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostUpdateAsync()
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        if (!ModelState.IsValid || Input.Id == Guid.Empty)
        {
            Categories = await LoadCategoriesAsync();
            ModelState.AddModelError(string.Empty, "Dữ liệu danh mục không hợp lệ.");
            return Page();
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        var response = await client.PutAsJsonAsync($"api/categories/{Input.Id}", new { name = Input.Name });
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to update category {CategoryId}. Status: {Status}", Input.Id, response.StatusCode);
            ModelState.AddModelError(string.Empty, "Không thể cập nhật danh mục. Vui lòng thử lại.");
            Categories = await LoadCategoriesAsync();
            return Page();
        }

        return RedirectToPage();
    }

    private async Task<IList<CategoryViewModel>> LoadCategoriesAsync()
    {
        var client = _clientFactory.CreateClient("SmartMenuApi");
        try
        {
            var categories = await client.GetFromJsonAsync<IList<CategoryViewModel>>("api/categories") ?? new List<CategoryViewModel>();
            return categories;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load categories");
            return new List<CategoryViewModel>();
        }
    }
}
