using FastEndpoints;
using MassTransit;
using MongoDB.Driver;
using SmartMenu.Catalog.Entities;
using SmartMenu.Catalog.Persistence;
using SmartMenu.Shared.IntegrationEvents;

namespace SmartMenu.Catalog.Features.CreateVenue;

public class CreateVenueRequest
{
    public string Name { get; set; } = default!;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int TableCount { get; set; }
}

public class CreateVenueResponse
{
    public string Id { get; set; } = default!;
    public string Name { get; set; } = default!;
    public int TableCount { get; set; }
}

public class CreateVenueEndpoint : Endpoint<CreateVenueRequest, CreateVenueResponse>
{
    private readonly CatalogDbContext _db;
    private readonly IPublishEndpoint _publishEndpoint;

    public CreateVenueEndpoint(CatalogDbContext db, IPublishEndpoint publishEndpoint)
    {
        _db = db;
        _publishEndpoint = publishEndpoint;
    }

    public override void Configure()
    {
        Post("/api/catalog/venues");
        Roles("SuperAdmin", "VenueAdmin");
        Summary(s =>
        {
            s.Summary = "Create a new venue";
            s.Description = "Creates a venue and publishes VenueCreatedIntegrationEvent";
        });
    }

    public override async Task HandleAsync(CreateVenueRequest req, CancellationToken ct)
    {
        var venue = new Venue
        {
            Name = req.Name,
            Address = req.Address,
            Phone = req.Phone,
            TableCount = req.TableCount,
            VenueId = MongoDB.Bson.ObjectId.GenerateNewId().ToString()
        };

        await _db.Venues.InsertOneAsync(venue, cancellationToken: ct);

        await _publishEndpoint.Publish(new VenueCreatedIntegrationEvent(
            venue.VenueId,
            venue.Name,
            venue.TableCount), ct);

        HttpContext.Response.StatusCode = 201;
        Response = new CreateVenueResponse
        {
            Id = venue.Id,
            Name = venue.Name,
            TableCount = venue.TableCount
        };
    }
}
