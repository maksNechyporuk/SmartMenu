using System.Security.Claims;
using FastEndpoints;
using MongoDB.Driver;
using SmartMenu.Ordering.Entities;
using SmartMenu.Ordering.Persistence;

namespace SmartMenu.Ordering.Features.ToggleShift;

public class ToggleShiftResponse
{
    public string UserId { get; set; } = default!;
    public bool IsOnDuty { get; set; }
}

public class ToggleShiftEndpoint : EndpointWithoutRequest<ToggleShiftResponse>
{
    private readonly OrderingDbContext _db;

    public ToggleShiftEndpoint(OrderingDbContext db)
    {
        _db = db;
    }

    public override void Configure()
    {
        Post("/api/ordering/staff/toggle-shift");
        Roles("Waiter");
        Summary(s =>
        {
            s.Summary = "Toggle shift on/off";
            s.Description = "Waiter toggles their on-duty/off-duty status";
        });
    }

    public override async Task HandleAsync(CancellationToken ct)
    {
        var userId = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId))
        {
            AddError("User not authenticated");
            await Send.ErrorsAsync(401, ct);
            return;
        }

        var staff = await _db.TenantStaffMembers
            .FindOneAsync(s => s.UserId == userId, ct);

        if (staff is null)
        {
            AddError("Staff member not found");
            await Send.ErrorsAsync(404, ct);
            return;
        }

        var newStatus = !staff.IsOnDuty;
        await _db.TenantStaffMembers.UpdateOneAsync(
            s => s.UserId == userId,
            Builders<StaffMember>.Update.Set(s => s.IsOnDuty, newStatus),
            ct);

        await Send.OkAsync(new ToggleShiftResponse
        {
            UserId = userId,
            IsOnDuty = newStatus
        }, ct);
    }
}
