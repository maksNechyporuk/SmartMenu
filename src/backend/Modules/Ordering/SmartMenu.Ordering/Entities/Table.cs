using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SmartMenu.Shared.Persistence;

namespace SmartMenu.Ordering.Entities;

public class Table : ITenantEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    public string VenueId { get; set; } = default!;
    public int Number { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
