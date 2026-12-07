using CommunityResource.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using CommunityResource.Application.Features.Resources.Interfaces;
using CommunityResource.Infrastructure.Data.Repositories;
using CommunityResource.Application.Features.Organizations.Interfaces;
using CommunityResource.Infrastructure.Data.Seeding;
namespace CommunityResource.Infrastructure.DependencyInjection;

public static class InfrastructureServiceRegistration
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string 'DefaultConnection' was not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlServer(connectionString));
        services.AddScoped<IResourceRepository, ResourceRepository>();
        services.AddScoped<IOrganizationRepository, OrganizationRepository>();
        services.AddScoped<DevelopmentDataSeeder>();
        return services;
    }
}