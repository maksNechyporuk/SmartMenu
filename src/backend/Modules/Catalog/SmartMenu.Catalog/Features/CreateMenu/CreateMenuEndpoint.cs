using FastEndpoints;
using MongoDB.Driver;
using SmartMenu.Catalog.Entities;
using SmartMenu.Catalog.Persistence;

namespace SmartMenu.Catalog.Features.CreateMenu;

public class CreateMenuRequest
{
    public string Name { get; set; } = default!;
    public List<CategoryDto> Categories { get; set; } = [];
}

public class CategoryDto
{
    public string Name { get; set; } = default!;
    public List<ProductDto> Products { get; set; } = [];
}

public class ProductDto
{
    public string Name { get; set; } = default!;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
}

public class CreateMenuResponse
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string VenueId { get; set; } = default!;
}

public class CreateMenuEndpoint : Endpoint<CreateMenuRequest, CreateMenuResponse>
{
    private readonly CatalogDbContext _db;

    public CreateMenuEndpoint(CatalogDbContext db)
    {
        _db = db;
    }

    public override void Configure()
    {
        Post("/api/catalog/menus");
        Roles("VenueAdmin", "Manager");
        Summary(s =>
        {
            s.Summary = "Create a menu";
            s.Description = "Creates a menu for the authenticated user's venue";
        });
    }

    public override async Task HandleAsync(CreateMenuRequest req, CancellationToken ct)
    {
        var menu = new Menu
        {
            Name = req.Name,
            Categories = req.Categories.Select(c => new Category
            {
                Name = c.Name,
                Products = c.Products.Select(p => new Product
                {
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl
                }).ToList()
            }).ToList()
        };

        await _db.TenantMenus.InsertOneAsync(menu, ct);

        await Send.ResponseAsync(new CreateMenuResponse
        {
            Id = menu.Id,
            Name = menu.Name,
            VenueId = menu.VenueId
        }, 201, ct);
    }
}
