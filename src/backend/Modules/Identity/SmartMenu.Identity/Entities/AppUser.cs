using Microsoft.AspNetCore.Identity;

namespace SmartMenu.Identity.Entities;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = default!;
    public string? VenueId { get; set; }
}
