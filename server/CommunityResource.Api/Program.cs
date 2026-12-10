using CommunityResource.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using CommunityResource.Application.DependencyInjection;
using CommunityResource.Application.Features.Organizations.DTOs;
using CommunityResource.Application.Features.Organizations.Services;
using CommunityResource.Application.Features.Resources.DTOs;
using CommunityResource.Application.Features.Resources.Services;
using CommunityResource.Application.Features.Benefits.Services;
using CommunityResource.Domain.Enums;
using CommunityResource.Infrastructure.DependencyInjection;
using CommunityResource.Infrastructure.Data.Seeding;
using CommunityResource.Api.Errors;
using CommunityResource.Api.Validation;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration)
    .AddOpenApi()
    .AddSwaggerGen();

builder.Services.AddHealthChecks();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularUI", policy =>
    {
        var allowedOrigins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];
        Console.WriteLine($"CORS allowed origins: {string.Join(", ", allowedOrigins)}");
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ApiExceptionHandler>();

var app = builder.Build();
// Apply database migrations when explicitly enabled.
if (app.Configuration.GetValue<bool>("Database:MigrateOnStartup"))
{
    await using var scope = app.Services.CreateAsyncScope();

    var dbContext = scope.ServiceProvider
        .GetRequiredService<ApplicationDbContext>();

    await dbContext.Database.MigrateAsync();

    app.Logger.LogInformation(
        "Database migrations applied successfully.");
}
if (app.Environment.IsDevelopment() &&
    app.Configuration.GetValue<bool>("DevelopmentDataSeeding:Enabled"))
{
    await using var scope = app.Services.CreateAsyncScope();
    var seeder = scope.ServiceProvider.GetRequiredService<DevelopmentDataSeeder>();
    var result = await seeder.SeedAsync();
    app.Logger.LogInformation(
        "Development data seeding added {OrganizationCount} organizations and {ResourceCount} resources.",
        result.OrganizationsAdded,
        result.ResourcesAdded);
}

app.UseExceptionHandler();
app.UseCors("AllowAngularUI");
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (app.Configuration.GetValue<bool>("HttpsRedirection:Enabled", true))
{
    app.UseHttpsRedirection();
}

app.MapHealthChecks("/health");

// Organization endpoints
var organizations = app.MapGroup("/api/organizations")
    .WithTags("Organizations");

organizations.MapPost("/", async (
    CreateOrganizationRequest request,
    OrganizationService service,
    CancellationToken cancellationToken) =>
{
    var organization = await service.CreateAsync(request, cancellationToken);
    return Results.Created($"/api/organizations/{organization.Id}", organization);
}).AddValidation<CreateOrganizationRequest>();

organizations.MapGet("/", async (
    OrganizationService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.GetAllAsync(cancellationToken);
    return Results.Ok(result);
});

organizations.MapGet("/{id:guid}", async (
    Guid id,
    OrganizationService service,
    CancellationToken cancellationToken) =>
{
    var organization = await service.GetByIdAsync(id, cancellationToken);
    return organization is null
        ? Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Organization not found.")
        : Results.Ok(organization);
});

organizations.MapPut("/{id:guid}", async (
    Guid id,
    UpdateOrganizationRequest request,
    OrganizationService service,
    CancellationToken cancellationToken) =>
{
    var organization = await service.UpdateAsync(id, request, cancellationToken);
    return organization is null
        ? Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Organization not found.")
        : Results.Ok(organization);
}).AddValidation<UpdateOrganizationRequest>();

organizations.MapDelete("/{id:guid}", async (
    Guid id,
    OrganizationService service,
    CancellationToken cancellationToken) =>
{
    var success = await service.DeactivateAsync(id, cancellationToken);
    return success
        ? Results.NoContent()
        : Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Organization not found.");
});
// Resource endpoints
var resources = app.MapGroup("/api/resources")
    .WithTags("Resources");

resources.MapPost("/", async (
    CreateResourceRequest request,
    ResourceService service,
    CancellationToken cancellationToken) =>
{
    var resource = await service.CreateAsync(request, cancellationToken);
    return Results.Created($"/api/resources/{resource.Id}", resource);
}).AddValidation<CreateResourceRequest>();

resources.MapGet("/", async (
    ResourceService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.GetAllAsync(cancellationToken);
    return Results.Ok(result);
});

resources.MapGet("/search", async (
    string? searchTerm,
    ResourceCategory? category,
    string? city,
    string? state,
    ResourceService service,
    CancellationToken cancellationToken,
    int page = 1,
    int pageSize = 10) =>
{
    if (page < 1)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            [nameof(page)] = ["Page must be greater than or equal to 1."]
        });
    }

    if (pageSize is < 1 or > 100)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            [nameof(pageSize)] = ["Page size must be between 1 and 100."]
        });
    }

    var result = await service.SearchAsync(
        searchTerm,
        category,
        city,
        state,
        page,
        pageSize,
        cancellationToken);

    return Results.Ok(result);
});

resources.MapGet("/{id:guid}", async (
    Guid id,
    ResourceService service,
    CancellationToken cancellationToken) =>
{
    var resource = await service.GetByIdAsync(id, cancellationToken);
    return resource is null
        ? Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Resource not found.")
        : Results.Ok(resource);
});

resources.MapPut("/{id:guid}", async (
    Guid id,
    UpdateResourceRequest request,
    ResourceService service,
    CancellationToken cancellationToken) =>
{
    var success = await service.UpdateAsync(id, request, cancellationToken);
    return success
        ? Results.NoContent()
        : Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Resource not found.");
}).AddValidation<UpdateResourceRequest>();

resources.MapDelete("/{id:guid}", async (
    Guid id,
    ResourceService service,
    CancellationToken cancellationToken) =>
{
    var success = await service.DeleteAsync(id, cancellationToken);
    return success
        ? Results.NoContent()
        : Results.Problem(
            statusCode: StatusCodes.Status404NotFound,
            title: "Resource not found.");
});
var benefits = app.MapGroup("/api/benefits")
    .WithTags("Benefits");

benefits.MapGet("/", async (
    BenefitService service,
    CancellationToken cancellationToken) =>
{
    var result = await service.GetAllAsync(cancellationToken);
    return Results.Ok(result);
});
app.Run();

public partial class Program;

