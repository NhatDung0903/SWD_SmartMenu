using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using SmartMenu.AdminPortal.ViewModels;

namespace SmartMenu.AdminPortal.Pages.Auth;

public sealed class RegisterModel : PageModel
{
    private static readonly string[] SelfRegisterRoles = { "BrandManager", "StoreStaff" };
    private readonly IHttpClientFactory _clientFactory;
    private readonly ILogger<RegisterModel> _logger;

    [BindProperty]
    public RegisterInput Input { get; set; } = new();

    public List<SelectListItem> RoleOptions { get; private set; } = new();
    public string? SuccessMessage { get; private set; }
    public string? ErrorMessage { get; private set; }

    public RegisterModel(IHttpClientFactory clientFactory, ILogger<RegisterModel> logger)
    {
        _clientFactory = clientFactory;
        _logger = logger;
    }

    public async Task OnGetAsync()
    {
        await LoadRolesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadRolesAsync();

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var client = _clientFactory.CreateClient("SmartMenuApi");
        try
        {
            var response = await client.PostAsJsonAsync("api/auth/register", Input);
            if (response.IsSuccessStatusCode)
            {
                SuccessMessage = "Đăng ký tài khoản thành công! Bạn có thể đăng nhập ngay bây giờ.";
                ModelState.Clear();
                Input = new RegisterInput();
                await LoadRolesAsync();
                return Page();
            }

            const string fallbackError = "Không thể đăng ký tài khoản. Vui lòng thử lại.";
            var problem = await response.Content.ReadFromJsonAsync<ProblemDetails>();
            if (!string.IsNullOrWhiteSpace(problem?.Detail))
            {
                ErrorMessage = ToUserMessage(problem.Detail, fallbackError);
            }
            else
            {
                var message = await response.Content.ReadAsStringAsync();
                ErrorMessage = ToUserMessage(string.IsNullOrWhiteSpace(message) ? null : message, fallbackError);
            }
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Register request failed for {Email}", Input.Email);
            ErrorMessage = "Không thể kết nối tới máy chủ. Vui lòng kiểm tra lại cấu hình hoặc thử lại sau.";
        }

        return Page();
    }

    private async Task LoadRolesAsync()
    {
        try
        {
            var client = _clientFactory.CreateClient("SmartMenuApi");
            var roles = await client.GetFromJsonAsync<List<RoleResponse>>("api/users/roles");
            if (roles is null)
            {
                RoleOptions = new List<SelectListItem>();
                return;
            }

            var filtered = roles
                .Where(r => SelfRegisterRoles.Contains(r.Name, StringComparer.OrdinalIgnoreCase))
                .ToList();

            RoleOptions = filtered
                .Select(r => new SelectListItem(GetRoleDisplayName(r.Name), r.Id.ToString()))
                .ToList();

            if (Input.RoleId == Guid.Empty && RoleOptions.Count > 0)
            {
                Input.RoleId = Guid.Parse(RoleOptions[0].Value);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to load roles for registration.");
            RoleOptions = new List<SelectListItem>();
            ErrorMessage ??= "Không thể tải danh sách vai trò. Vui lòng thử lại sau.";
        }
    }

    private static string GetRoleDisplayName(string roleName) => roleName switch
    {
        "BrandManager" => "Quản lý thương hiệu",
        "StoreStaff" => "Nhân viên cửa hàng",
        "Administrator" => "Quản trị hệ thống",
        _ => roleName
    };

    private static string ToUserMessage(string? detail, string fallback)
    {
        var localized = LocalizeProblemDetail(detail);
        return string.IsNullOrWhiteSpace(localized) ? fallback : localized;
    }

    private static string LocalizeProblemDetail(string? detail) => detail switch
    {
        "The selected role was not found." => "Không tìm thấy vai trò đã chọn.",
        "This role cannot be self-registered." => "Vai trò này không hỗ trợ tự đăng ký.",
        _ => detail ?? string.Empty
    };

    private sealed record RoleResponse(Guid Id, string Name);
}
