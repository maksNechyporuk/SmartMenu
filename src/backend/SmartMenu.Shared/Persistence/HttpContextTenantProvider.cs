using Microsoft.AspNetCore.Http;

namespace SmartMenu.Shared.Persistence;

public class HttpContextTenantProvider : ITenantProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public HttpContextTenantProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? VenueId =>
        _httpContextAccessor.HttpContext?.User?.Claims
            .FirstOrDefault(c => c.Type == "venueId")?.Value;
}
