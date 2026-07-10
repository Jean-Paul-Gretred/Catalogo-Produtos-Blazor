using System.Security.Claims;

namespace CatalogoProdutosBlazor.Services;

public interface IUserContext
{
    int Id();
    string? Nome();
    string? Email();
    bool IsAuthenticated();
}

public sealed class UserContext : IUserContext
{
    private readonly IHttpContextAccessor _http;

    public UserContext(IHttpContextAccessor http)
    {
        _http = http;
    }

    public int Id()
    {
        var idStr = _http.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idStr, out var id) ? id : 0;
    }

    public bool IsAuthenticated() =>
        _http.HttpContext?.User?.Identity?.IsAuthenticated == true;

    public string? Nome() =>
        _http.HttpContext?.User.FindFirstValue(ClaimTypes.Name);

    public string? Email() =>
        _http.HttpContext?.User.FindFirstValue(ClaimTypes.Email);
}