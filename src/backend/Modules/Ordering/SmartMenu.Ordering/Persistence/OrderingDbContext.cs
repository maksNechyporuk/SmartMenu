using MongoDB.Driver;
using SmartMenu.Ordering.Entities;
using SmartMenu.Shared.Persistence;

namespace SmartMenu.Ordering.Persistence;

public class OrderingDbContext
{
    private readonly IMongoDatabase _database;
    private readonly ITenantProvider _tenantProvider;

    public OrderingDbContext(MongoDbSettings settings, ITenantProvider tenantProvider)
    {
        var client = new MongoClient(settings.ConnectionString);
        _database = client.GetDatabase(settings.OrderingDatabase);
        _tenantProvider = tenantProvider;
    }

    public IMongoCollection<Table> Tables => _database.GetCollection<Table>("tables");
    public IMongoCollection<ServiceRequest> ServiceRequests => _database.GetCollection<ServiceRequest>("service_requests");
    public IMongoCollection<StaffMember> StaffMembers => _database.GetCollection<StaffMember>("staff_members");

    public TenantFilteredCollection<Table> TenantTables =>
        new(Tables, _tenantProvider.VenueId ?? throw new UnauthorizedAccessException("venueId claim is missing"));

    public TenantFilteredCollection<ServiceRequest> TenantServiceRequests =>
        new(ServiceRequests, _tenantProvider.VenueId ?? throw new UnauthorizedAccessException("venueId claim is missing"));

    public TenantFilteredCollection<StaffMember> TenantStaffMembers =>
        new(StaffMembers, _tenantProvider.VenueId ?? throw new UnauthorizedAccessException("venueId claim is missing"));
}
