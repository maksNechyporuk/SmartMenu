using FastEndpoints;
using Microsoft.AspNetCore.SignalR;
using MongoDB.Driver;
using SmartMenu.Ordering.Entities;
using SmartMenu.Ordering.Hubs;
using SmartMenu.Ordering.Persistence;

namespace SmartMenu.Ordering.Features.CallWaiter;

public class CallWaiterRequest
{
    public string VenueId { get; set; } = default!;
    public int TableNumber { get; set; }
}

public class CallWaiterResponse
{
    public string RequestId { get; set; } = default!;
    public string Status { get; set; } = default!;
}

public class CallWaiterEndpoint : Endpoint<CallWaiterRequest, CallWaiterResponse>
{
    private readonly OrderingDbContext _db;
    private readonly IHubContext<NotificationHub> _hubContext;

    public CallWaiterEndpoint(OrderingDbContext db, IHubContext<NotificationHub> hubContext)
    {
        _db = db;
        _hubContext = hubContext;
    }

    public override void Configure()
    {
        Post("/api/ordering/call-waiter");
        AllowAnonymous();
        Summary(s =>
        {
            s.Summary = "Call a waiter";
            s.Description = "Customer calls a waiter for a specific table. Sends SignalR notification only to on-duty staff.";
        });
    }

    public override async Task HandleAsync(CallWaiterRequest req, CancellationToken ct)
    {
        var serviceRequest = new ServiceRequest
        {
            VenueId = req.VenueId,
            TableNumber = req.TableNumber,
            Type = "CallWaiter",
            Status = "Pending"
        };

        await _db.ServiceRequests.InsertOneAsync(serviceRequest, cancellationToken: ct);

        // Send notification only to on-duty staff in the same venue
        var onDutyStaff = await _db.StaffMembers
            .Find(s => s.VenueId == req.VenueId && s.IsOnDuty)
            .ToListAsync(ct);

        var onDutyUserIds = onDutyStaff.Select(s => s.UserId).ToList();

        if (onDutyUserIds.Count > 0)
        {
            await _hubContext.Clients.Users(onDutyUserIds).SendAsync("WaiterCalled", new
            {
                serviceRequest.Id,
                serviceRequest.VenueId,
                serviceRequest.TableNumber,
                serviceRequest.Type,
                serviceRequest.CreatedAt
            }, ct);
        }

        await Send.ResponseAsync(new CallWaiterResponse
        {
            RequestId = serviceRequest.Id,
            Status = serviceRequest.Status
        }, 201, ct);
    }
}
