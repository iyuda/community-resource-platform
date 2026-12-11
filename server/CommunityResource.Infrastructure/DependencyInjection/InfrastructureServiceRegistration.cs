using CommunityResource.Application.Features.Benefits.Interfaces;
using CommunityResource.Application.Features.Organizations.Interfaces;
using CommunityResource.Application.Features.Resources.Interfaces;
using CommunityResource.Infrastructure.Data;
using CommunityResource.Infrastructure.Data.Repositories;
using CommunityResource.Infrastructure.Data.Seeding;
using CommunityResource.Infrastructure.ExternalData.Benefits;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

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

        services.AddHttpClient<IBenefitDataProvider, NycOpenDataBenefitProvider>(
            client =>
            {
                client.BaseAddress = new Uri("https://data.cityofnewyork.us/");
            });

        return services;
    }
}
