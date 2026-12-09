using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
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

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySQL(connectionString);
    options.EnableDetailedErrors();
});

// Shared Bounded Context Dependency Injection.
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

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