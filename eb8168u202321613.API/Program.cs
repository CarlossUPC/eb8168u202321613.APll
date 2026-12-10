using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

using UrbanFood.API.Logistics.Application.Acl;
using UrbanFood.API.Logistics.Application.Internal.CommandServices;
using UrbanFood.API.Logistics.Application.Internal.QueryServices;
using UrbanFood.API.Logistics.Application.Services;
using UrbanFood.API.Logistics.Domain.Repositories;
using UrbanFood.API.Logistics.Infrastructure.Persistence.EFC.Repositories;
using UrbanFood.API.Logistics.Interfaces.Acl;

using UrbanFood.API.Operations.Application.Internal.CommandServices;
using UrbanFood.API.Operations.Application.Internal.OutboundServices.Acl;
using UrbanFood.API.Operations.Application.OutboundServices;
using UrbanFood.API.Operations.Application.Services;
using UrbanFood.API.Operations.Domain.Repositories;
using UrbanFood.API.Operations.Infrastructure.Persistence.EFC.Repositories;
using UrbanFood.API.Operations.Infrastructure.Persistence.EFC.Configuration.Seeders;

using UrbanFood.API.Shared.Domain.Repositories;
using UrbanFood.API.Shared.Infrastructure.Interfaces.ASP.Configuration;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using UrbanFood.API.Shared.Infrastructure.Persistence.EFC.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Configure lowercase URLs.
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
});

// Configure REST controllers and route naming.
builder.Services.AddControllers(options =>
{
    options.Conventions.Add(
        new KebabCaseRouteNamingConvention());
});

// Configure exception handling.
builder.Services.AddProblemDetails();

// Configure OpenAPI.
builder.Services.AddOpenApi();

// Configure database connection.
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Database connection string is not configured.");
}

// Configure persistence and database seeding.
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySQL(connectionString);

    options.EnableDetailedErrors();

    options.UseSeeding((context, _) =>
    {
        CustomerSeeder.Seed(context);
    });

    options.UseAsyncSeeding(
        async (context, _, cancellationToken) =>
        {
            await CustomerSeeder.SeedAsync(
                context,
                cancellationToken);
        });
});

// Shared Bounded Context Dependency Injection.
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Logistics Bounded Context Dependency Injection.
builder.Services.AddScoped<
    IRiderRepository, RiderRepository>();

builder.Services.AddScoped<
    IRiderCommandService, RiderCommandService>();

builder.Services.AddScoped<
    IRiderQueryService, RiderQueryService>();

builder.Services.AddScoped<
    ILogisticsContextFacade, LogisticsContextFacade>();

// Operations Bounded Context Dependency Injection.
builder.Services.AddScoped<
    ICustomerRepository, CustomerRepository>();

builder.Services.AddScoped<
    IDeliveryRepository, DeliveryRepository>();

builder.Services.AddScoped<
    IExternalLogisticsService, ExternalLogisticsService>();

builder.Services.AddScoped<
    IDeliveryCommandService, DeliveryCommandService>();

var app = builder.Build();

// Initialize the database and seed customers.
await using (var scope =
    app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await context.Database.EnsureCreatedAsync();
}

// Configure exception handling middleware.
app.UseExceptionHandler();

// Configure OpenAPI and Scalar.
app.MapOpenApi();
app.MapScalarApiReference();

// Configure HTTPS redirection.
app.UseHttpsRedirection();

// Map REST controllers.
app.MapControllers();

app.Run();