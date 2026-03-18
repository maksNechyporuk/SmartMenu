using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SmartMenu.Shared.Persistence;

namespace SmartMenu.Ordering.Entities;

public class StaffMember : ITenantEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;
    public string UserId { get; set; } = default!;
    public string VenueId { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Role { get; set; } = default!;
    public bool IsOnDuty { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
