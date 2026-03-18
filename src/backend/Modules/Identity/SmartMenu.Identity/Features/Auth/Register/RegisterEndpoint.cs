using FastEndpoints;
using Microsoft.AspNetCore.Identity;
using SmartMenu.Identity.Entities;
using SmartMenu.Shared.Auth;

namespace SmartMenu.Identity.Features.Auth.Register;

public class RegisterRequest
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string? VenueId { get; set; }
    public string Role { get; set; } = AppRoles.VenueAdmin;
}

public class RegisterResponse
{
    public string UserId { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Role { get; set; } = default!;
}

public class RegisterEndpoint : Endpoint<RegisterRequest, RegisterResponse>
{
    private readonly UserManager<AppUser> _userManager;

    public RegisterEndpoint(UserManager<AppUser> userManager)
    {
        _userManager = userManager;
    }

    public override void Configure()
    {
        Post("/api/identity/auth/register");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Register a new user";
            s.Description = "Creates a new user with the specified role";
        });
    }

    public override async Task HandleAsync(RegisterRequest req, CancellationToken ct)
    {
        var user = new AppUser
        {
            UserName = req.Email,
            Email = req.Email,
            FullName = req.FullName,
            VenueId = req.VenueId
        };

        var result = await _userManager.CreateAsync(user, req.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                AddError(error.Description);
            await Send.ErrorsAsync(cancellation: ct);
            return;
        }

        await _userManager.AddToRoleAsync(user, req.Role);

        await Send.ResponseAsync(new RegisterResponse
        {
            UserId = user.Id,
            Email = user.Email!,
            Role = req.Role
        }, 201, ct);
    }
}
