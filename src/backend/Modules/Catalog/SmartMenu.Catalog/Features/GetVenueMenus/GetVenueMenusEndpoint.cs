using FastEndpoints;
using MongoDB.Driver;
using SmartMenu.Catalog.Entities;
using SmartMenu.Catalog.Persistence;

namespace SmartMenu.Catalog.Features.GetVenueMenus;

public class GetVenueMenusRequest
{
    [QueryParam]
    public string VenueId { get; set; } = default!;
}

public class GetVenueMenusEndpoint : Endpoint<GetVenueMenusRequest, List<Menu>>
{
    private readonly CatalogDbContext _db;

    public GetVenueMenusEndpoint(CatalogDbContext db)
    {
        _db = db;
    }

    public override void Configure()
    {
        Get("/api/catalog/menus");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Get menus for a venue";
            s.Description = "Returns all menus for the specified venue";
        });
    }

    public override async Task HandleAsync(GetVenueMenusRequest req, CancellationToken ct)
    {
        var menus = await _db.Menus
            .Find(m => m.VenueId == req.VenueId)
            .ToListAsync(ct);

        await Send.OkAsync(menus, ct);
    }
}
