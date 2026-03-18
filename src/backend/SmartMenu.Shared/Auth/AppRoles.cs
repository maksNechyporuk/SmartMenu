namespace SmartMenu.Shared.Auth;

public static class AppRoles
{
    public const string SuperAdmin = "SuperAdmin";
    public const string VenueAdmin = "VenueAdmin";
    public const string Manager = "Manager";
    public const string Waiter = "Waiter";

    public static readonly string[] All = [SuperAdmin, VenueAdmin, Manager, Waiter];
}
