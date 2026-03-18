namespace SmartMenu.Shared.IntegrationEvents;

public record StaffCreatedIntegrationEvent(
    string UserId,
    string VenueId,
    string FullName,
    string Role);
