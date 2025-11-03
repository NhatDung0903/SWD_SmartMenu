using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.Services;
using SmartMenu.AdminPortal.ViewModels;

namespace SmartMenu.AdminPortal.Pages.Products;

public sealed class EditModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<EditModel> _logger;
    private readonly IAccessTokenStore _tokenStore;

    [BindProperty(SupportsGet = true)]
    public Guid Id { get; set; }

    [BindProperty]
    public ProductEditorInput Input { get; set; } = new();

    public IList<CategoryViewModel> Categories { get; private set; } = new List<CategoryViewModel>();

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
        Categories = await client.GetFromJsonAsync<IList<CategoryViewModel>>("api/categories") ?? new List<CategoryViewModel>();
        var product = await client.GetFromJsonAsync<ProductViewModel>($"api/products/{Id}");
        if (product is null)
        {
            return RedirectToPage("Index");
        }

        Input = new ProductEditorInput
        {
            Sku = product.Sku,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImageUrl = product.ImageUrl,
            NutritionJson = product.NutritionJson,
            CategoryId = product.CategoryId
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
            await LoadCategoriesAsync();
            return Page();
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        var response = await client.PutAsJsonAsync($"api/products/{Id}", Input);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("Failed to update product {ProductId}. Status: {Status}", Id, response.StatusCode);
            ModelState.AddModelError(string.Empty, "Không thể cập nhật sản phẩm. Vui lòng thử lại.");
            await LoadCategoriesAsync();
            return Page();
        }

        return RedirectToPage("Index");
    }

    private async Task LoadCategoriesAsync()
    {
        var client = _clientFactory.CreateClient("SmartMenuApi");
        Categories = await client.GetFromJsonAsync<IList<CategoryViewModel>>("api/categories") ?? new List<CategoryViewModel>();
    }
}
