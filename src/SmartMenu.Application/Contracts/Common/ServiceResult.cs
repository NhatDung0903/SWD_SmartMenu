namespace SmartMenu.Application.Contracts.Common;

public record ServiceResult(bool Succeeded, string? Error = null)
{
    public static ServiceResult Success() => new(true, null);
    public static ServiceResult Failure(string error) => new(false, error);
}
