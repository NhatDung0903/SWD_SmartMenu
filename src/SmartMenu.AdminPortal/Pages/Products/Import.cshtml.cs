using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.Services;

namespace SmartMenu.AdminPortal.Pages.Products;

public sealed class ImportModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<ImportModel> _logger;
    private readonly IAccessTokenStore _tokenStore;

    [BindProperty]
    public IFormFile? CsvFile { get; set; }

    public ImportModel(IHttpClientFactory clientFactory, ILogger<ImportModel> logger, IAccessTokenStore tokenStore)
    {
        _clientFactory = clientFactory;
        _logger = logger;
        _tokenStore = tokenStore;
    }

    public IActionResult OnGet()
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (string.IsNullOrWhiteSpace(_tokenStore.GetToken()))
        {
            return RedirectToPage("/Auth/Login");
        }

        if (CsvFile is null || CsvFile.Length == 0)
        {
            ModelState.AddModelError(string.Empty, "Vui lòng chọn tệp CSV để tải lên.");
            return Page();
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(CsvFile.OpenReadStream()), "file", CsvFile.FileName);

        var response = await client.PostAsync("api/products/import", content);
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();
            _logger.LogWarning("Bulk import failed. Status: {Status}, Body: {Body}", response.StatusCode, error);
            ModelState.AddModelError(string.Empty, "Nhập dữ liệu thất bại. Vui lòng kiểm tra tệp và thử lại.");
            return Page();
        }

        TempData["ImportSuccess"] = "Yêu cầu nhập dữ liệu đã được tiếp nhận.";
        return RedirectToPage("Index");
    }
}
