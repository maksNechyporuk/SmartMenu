using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SmartMenu.Shared.Persistence;

namespace SmartMenu.Ordering.Entities;

public class ServiceRequest : ITenantEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    public string VenueId { get; set; } = default!;
    public int TableNumber { get; set; }
    public string Type { get; set; } = default!; // e.g. "CallWaiter"
    public string? AssignedWaiterId { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
