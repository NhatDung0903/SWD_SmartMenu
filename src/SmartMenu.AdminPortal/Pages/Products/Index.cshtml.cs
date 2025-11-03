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

public sealed class IndexModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<IndexModel> _logger;
    private readonly IAccessTokenStore _tokenStore;

    public IList<ProductViewModel> Products { get; private set; } = new List<ProductViewModel>();
    public IList<CategoryViewModel> Categories { get; private set; } = new List<CategoryViewModel>();

    [BindProperty(SupportsGet = true)]
    public Guid? CategoryId { get; set; }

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

        var client = _clientFactory.CreateClient("SmartMenuApi");
        try
        {
            Categories = await client.GetFromJsonAsync<IList<CategoryViewModel>>("api/categories") ?? new List<CategoryViewModel>();
            var query = "api/products" + (CategoryId.HasValue ? $"?categoryId={CategoryId}" : string.Empty);
            Products = await client.GetFromJsonAsync<IList<ProductViewModel>>(query) ?? new List<ProductViewModel>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load products");
            Products = new List<ProductViewModel>();
        }

        return Page();
    }
}
