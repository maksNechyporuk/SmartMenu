using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using SmartMenu.Shared.Persistence;

namespace SmartMenu.Catalog.Entities;

public class Menu : ITenantEntity
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; set; } = default!;

    public string VenueId { get; set; } = default!;
    public string Name { get; set; } = default!;
    public List<Category> Categories { get; set; } = [];
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Category
{
    public string Name { get; set; } = default!;
    public List<Product> Products { get; set; } = [];
}

public class Product
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}
