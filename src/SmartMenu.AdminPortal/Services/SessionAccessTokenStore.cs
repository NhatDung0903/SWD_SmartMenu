using Microsoft.AspNetCore.Http;

namespace SmartMenu.AdminPortal.Services;

public sealed class SessionAccessTokenStore : IAccessTokenStore
{
    private const string TokenKey = "SmartMenu.AccessToken";
    private readonly IHttpContextAccessor _httpContextAccessor;

    public SessionAccessTokenStore(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public void SetToken(string token)
    {
        _httpContextAccessor.HttpContext?.Session.SetString(TokenKey, token);
    }

    public string? GetToken()
    {
        return _httpContextAccessor.HttpContext?.Session.GetString(TokenKey);
    }

    public void Clear()
    {
        _httpContextAccessor.HttpContext?.Session.Remove(TokenKey);
    }
}
