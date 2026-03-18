using MongoDB.Driver;
using SmartMenu.Catalog.Entities;
using SmartMenu.Shared.Persistence;

namespace SmartMenu.Catalog.Persistence;

public class CatalogDbContext
{
    private readonly IMongoDatabase _database;
    private readonly ITenantProvider _tenantProvider;

    public CatalogDbContext(MongoDbSettings settings, ITenantProvider tenantProvider)
    {
        var client = new MongoClient(settings.ConnectionString);
        _database = client.GetDatabase(settings.CatalogDatabase);
        _tenantProvider = tenantProvider;
    }

    public IMongoCollection<Venue> Venues => _database.GetCollection<Venue>("venues");
    public IMongoCollection<Menu> Menus => _database.GetCollection<Menu>("menus");

    public TenantFilteredCollection<Venue> TenantVenues =>
        new(Venues, _tenantProvider.VenueId ?? throw new UnauthorizedAccessException("venueId claim is missing"));

    public TenantFilteredCollection<Menu> TenantMenus =>
        new(Menus, _tenantProvider.VenueId ?? throw new UnauthorizedAccessException("venueId claim is missing"));
}
