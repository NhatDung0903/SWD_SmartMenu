namespace SmartMenu.AdminPortal.Services;

public interface IAccessTokenStore
{
    void SetToken(string token);
    string? GetToken();
    void Clear();
}
