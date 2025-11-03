using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.ViewModels;

namespace SmartMenu.AdminPortal.Pages.Public;

public sealed class PlaylistsModel : PageModel
{
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<PlaylistsModel> _logger;

    public IList<PublicPlaylistSummaryViewModel> Playlists { get; private set; } = new List<PublicPlaylistSummaryViewModel>();
    public PublicPlaylistDetailViewModel? SelectedPlaylist { get; private set; }

    [BindProperty]
    public CreateOrderInput OrderInput { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public Guid? PlaylistId { get; set; }

    public string? SuccessMessage { get; private set; }
    public string? ErrorMessage { get; private set; }

    public PlaylistsModel(IHttpClientFactory clientFactory, ILogger<PlaylistsModel> logger)
    {
        _clientFactory = clientFactory;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        await LoadPlaylistsAsync();

        if (PlaylistId.HasValue && PlaylistId.Value != Guid.Empty)
        {
            await LoadSelectedPlaylistAsync(PlaylistId.Value);
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadPlaylistsAsync();

        if (!ModelState.IsValid)
        {
            if (OrderInput.PlaylistId != Guid.Empty)
            {
                await LoadSelectedPlaylistAsync(OrderInput.PlaylistId);
            }
            return Page();
        }

        var selectedItems = OrderInput.Items
            .Where(i => i.Quantity > 0)
            .Select(i => new { i.ProductId, i.Quantity })
            .ToList();

        if (!selectedItems.Any())
        {
            ModelState.AddModelError(string.Empty, "Vui lòng chọn ít nhất một sản phẩm.");
            if (OrderInput.PlaylistId != Guid.Empty)
            {
                await LoadSelectedPlaylistAsync(OrderInput.PlaylistId);
            }
            return Page();
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        var payload = new
        {
            PlaylistId = OrderInput.PlaylistId,
            OrderInput.CustomerName,
            OrderInput.CustomerEmail,
            OrderInput.CustomerPhone,
            OrderInput.Notes,
            Items = selectedItems
        };

        try
        {
            var response = await client.PostAsJsonAsync("api/public/orders", payload);
            if (response.IsSuccessStatusCode)   
            {
                SuccessMessage = "Đặt món thành công! Chúng tôi sẽ liên hệ xác nhận đơn hàng của bạn.";
                OrderInput = new CreateOrderInput();
                SelectedPlaylist = null;
                PlaylistId = null;
            }
            else
            {
                var problem = await TryReadProblemAsync(response);
                ErrorMessage = problem ?? "Không thể gửi đơn hàng. Vui lòng thử lại.";
                if (OrderInput.PlaylistId != Guid.Empty)
                {
                    await LoadSelectedPlaylistAsync(OrderInput.PlaylistId);
                }
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Đặt món thất bại");
            ErrorMessage = "Không thể kết nối đến hệ thống. Vui lòng thử lại sau.";
            if (OrderInput.PlaylistId != Guid.Empty)
            {
                await LoadSelectedPlaylistAsync(OrderInput.PlaylistId);
            }
        }

        return Page();
    }

    private static async Task<string?> TryReadProblemAsync(HttpResponseMessage response)
    {
        try
        {
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            return problem?.Detail ?? problem?.Title;
        }
        catch
        {
            return null;
        }
    }

    private async Task LoadPlaylistsAsync()
    {
        var client = _clientFactory.CreateClient("SmartMenuApi");
        try
        {
            var playlists = await client.GetFromJsonAsync<IList<PublicPlaylistSummaryViewModel>>("api/public/playlists");
            Playlists = playlists ?? new List<PublicPlaylistSummaryViewModel>();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Không thể tải danh sách phát công khai");
            Playlists = new List<PublicPlaylistSummaryViewModel>();
            ErrorMessage ??= "Không thể tải danh sách phát. Vui lòng thử lại sau.";
        }
    }

    private async Task LoadSelectedPlaylistAsync(Guid playlistId)
    {
        var client = _clientFactory.CreateClient("SmartMenuApi");
        try
        {
            var detail = await client.GetFromJsonAsync<PublicPlaylistDetailViewModel>($"api/public/playlists/{playlistId}");
            if (detail is null)
            {
                ErrorMessage = "Danh sách phát không tồn tại hoặc không thể truy cập.";
                return;
            }

            SelectedPlaylist = detail;
            PlaylistId = playlistId;
            OrderInput.PlaylistId = playlistId;
            OrderInput.Items = detail.Products
                .Select(p => new OrderItemInput
                {
                    ProductId = p.ProductId,
                    ProductName = p.Name,
                    ProductSku = p.Sku,
                    Price = p.Price,
                    Quantity = 0,
                    Availability = p.Availability
                })
                .ToList();
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Không thể tải chi tiết danh sách phát {PlaylistId}", playlistId);
            ErrorMessage = "Không thể tải thông tin danh sách phát. Vui lòng thử lại.";
        }
    }

    public sealed class CreateOrderInput
    {
        [Required(ErrorMessage = "Vui lòng chọn danh sách phát.")]
        public Guid PlaylistId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
        [StringLength(150)]
        [Display(Name = "Họ và tên")]
        public string CustomerName { get; set; } = string.Empty;

        [EmailAddress]
        [Display(Name = "Email liên hệ")]
        public string CustomerEmail { get; set; } = string.Empty;

        [Display(Name = "Số điện thoại")]
        [StringLength(30)]
        public string CustomerPhone { get; set; } = string.Empty;

        [Display(Name = "Ghi chú")]
        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;

        public IList<OrderItemInput> Items { get; set; } = new List<OrderItemInput>();
    }

    public sealed class OrderItemInput
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductSku { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool Availability { get; set; }

        [Range(0, 20, ErrorMessage = "Số lượng phải nằm trong khoảng 0 - 20.")]
        public int Quantity { get; set; }
    }
}
