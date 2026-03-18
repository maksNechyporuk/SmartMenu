namespace SmartMenu.Shared.IntegrationEvents;

public record VenueCreatedIntegrationEvent(
    string VenueId,
    string Name,
    int TableCount);
