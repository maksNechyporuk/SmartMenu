using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SmartMenu.Shared.Persistence;

namespace SmartMenu.Catalog.Entities;

public class Venue : ITenantEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    public string Name { get; set; } = default!;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int TableCount { get; set; }
    public string VenueId { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
