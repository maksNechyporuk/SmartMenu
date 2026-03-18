using MassTransit;
using Microsoft.Extensions.Logging;
using SmartMenu.Ordering.Entities;
using SmartMenu.Ordering.Persistence;
using SmartMenu.Shared.IntegrationEvents;

namespace SmartMenu.Ordering.Consumers;

public class VenueCreatedConsumer : IConsumer<VenueCreatedIntegrationEvent>
{
    private readonly OrderingDbContext _db;
    private readonly ILogger<VenueCreatedConsumer> _logger;

    public VenueCreatedConsumer(OrderingDbContext db, ILogger<VenueCreatedConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<VenueCreatedIntegrationEvent> context)
    {
        var evt = context.Message;
        _logger.LogInformation("Received VenueCreatedIntegrationEvent for Venue {VenueId} with {TableCount} tables",
            evt.VenueId, evt.TableCount);

        var tables = Enumerable.Range(1, evt.TableCount)
            .Select(n => new Table
            {
                VenueId = evt.VenueId,
                Number = n
            })
            .ToList();

        if (tables.Count > 0)
        {
            await _db.Tables.InsertManyAsync(tables, cancellationToken: context.CancellationToken);
            _logger.LogInformation("Created {Count} tables for Venue {VenueId}", tables.Count, evt.VenueId);
        }
    }
}
