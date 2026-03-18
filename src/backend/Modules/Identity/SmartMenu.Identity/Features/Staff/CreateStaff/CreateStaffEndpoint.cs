using FastEndpoints;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using SmartMenu.Identity.Entities;
using SmartMenu.Shared.Auth;
using SmartMenu.Shared.IntegrationEvents;

namespace SmartMenu.Identity.Features.Staff.CreateStaff;

public class CreateStaffRequest
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string FullName { get; set; } = default!;
}

public class CreateStaffResponse
{
    public string UserId { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Role { get; set; } = default!;
}

public class CreateStaffEndpoint : Endpoint<CreateStaffRequest, CreateStaffResponse>
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IPublishEndpoint _publishEndpoint;

    public CreateStaffEndpoint(UserManager<AppUser> userManager, IPublishEndpoint publishEndpoint)
    {
        _userManager = userManager;
        _publishEndpoint = publishEndpoint;
    }

    public override void Configure()
    {
        Post("/api/identity/staff");
        Roles(AppRoles.VenueAdmin, AppRoles.Manager);
        Summary(s =>
        {
            s.Summary = "Create a waiter";
            s.Description = "VenueAdmin or Manager can create Waiter staff members";
        });
    }

    public override async Task HandleAsync(CreateStaffRequest req, CancellationToken ct)
    {
        var venueId = User.Claims.FirstOrDefault(c => c.Type == "venueId")?.Value;
        if (string.IsNullOrEmpty(venueId))
        {
            AddError("venueId claim is missing");
            await Send.ErrorsAsync(403, ct);
            return;
        }

        var user = new AppUser
        {
            UserName = req.Email,
            Email = req.Email,
            FullName = req.FullName,
            VenueId = venueId
        };

        var result = await _userManager.CreateAsync(user, req.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                AddError(error.Description);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await _userManager.AddToRoleAsync(user, AppRoles.Waiter);

        await _publishEndpoint.Publish(new StaffCreatedIntegrationEvent(
            user.Id,
            venueId,
            user.FullName,
            AppRoles.Waiter), ct);

        await Send.ResponseAsync(new CreateStaffResponse
        {
            UserId = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            Role = AppRoles.Waiter
        }, 201, ct);
    }
}
