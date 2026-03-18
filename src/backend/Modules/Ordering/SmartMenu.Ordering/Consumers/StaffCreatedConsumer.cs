using MassTransit;
using Microsoft.Extensions.Logging;
using SmartMenu.Ordering.Entities;
using SmartMenu.Ordering.Persistence;
using SmartMenu.Shared.IntegrationEvents;

namespace SmartMenu.Ordering.Consumers;

public class StaffCreatedConsumer : IConsumer<StaffCreatedIntegrationEvent>
{
    private readonly OrderingDbContext _db;
    private readonly ILogger<StaffCreatedConsumer> _logger;

    public StaffCreatedConsumer(OrderingDbContext db, ILogger<StaffCreatedConsumer> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<StaffCreatedIntegrationEvent> context)
    {
        var evt = context.Message;
        _logger.LogInformation("Received StaffCreatedIntegrationEvent for User {UserId} in Venue {VenueId}",
            evt.UserId, evt.VenueId);

        var staffMember = new StaffMember
        {
            UserId = evt.UserId,
            VenueId = evt.VenueId,
            FullName = evt.FullName,
            Role = evt.Role,
            IsOnDuty = false
        };

        await _db.StaffMembers.InsertOneAsync(staffMember, cancellationToken: context.CancellationToken);
        _logger.LogInformation("Created StaffMember for User {UserId} in Venue {VenueId}", evt.UserId, evt.VenueId);
    }
}
