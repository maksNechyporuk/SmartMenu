using System.Text;
using FastEndpoints;
using FastEndpoints.Swagger;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using SmartMenu.Catalog;
using SmartMenu.Identity;
using SmartMenu.Identity.Persistence;
using SmartMenu.Ordering;
using SmartMenu.Ordering.Consumers;
using SmartMenu.Ordering.Hubs;
using SmartMenu.Shared.Auth;
using SmartMenu.Shared.Persistence;

var builder = WebApplication.CreateBuilder(args);

// JWT settings
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>() ?? new JwtSettings();
builder.Services.AddSingleton(jwtSettings);

// MongoDB settings
var mongoSettings = builder.Configuration.GetSection("MongoDb").Get<MongoDbSettings>() ?? new MongoDbSettings();

// Tenant provider
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantProvider, HttpContextTenantProvider>();

// Modules
var identityConnectionString = builder.Configuration.GetConnectionString("IdentityDb")
    ?? "Host=localhost;Port=5432;Database=smartmenu_identity;Username=postgres;Password=postgres";
builder.Services.AddIdentityModule(identityConnectionString);
builder.Services.AddCatalogModule(mongoSettings);
builder.Services.AddOrderingModule(mongoSettings);

// Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
    };

    // Allow SignalR to receive token from query string
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            var accessToken = context.Request.Query["access_token"];
            var path = context.HttpContext.Request.Path;
            if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                context.Token = accessToken;
            return Task.CompletedTask;
        }
    };
});
builder.Services.AddAuthorization();

// FastEndpoints
builder.Services.AddFastEndpoints();
builder.Services.SwaggerDocument();

// MassTransit (In-Memory)
builder.Services.AddMassTransit(cfg =>
{
    cfg.AddConsumer<VenueCreatedConsumer>();
    cfg.AddConsumer<StaffCreatedConsumer>();

    cfg.UsingInMemory((context, inMemoryCfg) =>
    {
        inMemoryCfg.ConfigureEndpoints(context);
    });
});

// SignalR
builder.Services.AddSignalR();

var app = builder.Build();

// Auto-migrate Identity DB and seed roles
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
    await db.Database.EnsureCreatedAsync();

    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    foreach (var role in AppRoles.All)
    {
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new IdentityRole(role));
    }
}

app.UseAuthentication();
app.UseAuthorization();

app.UseFastEndpoints();
app.UseSwaggerGen();

app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
