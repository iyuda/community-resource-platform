using CommunityResource.Domain.Entities;
using CommunityResource.Domain.Enums;
using CommunityResource.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CommunityResource.Api.Tests;

public class ApiWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string databaseName = $"CommunityResourceApiTests-{Guid.NewGuid():N}";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ApplicationDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<ApplicationDbContext>>();
            services.RemoveAll<ApplicationDbContext>();
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase(databaseName));

            using var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            Seed(context);
        });
    }

    private static void Seed(ApplicationDbContext context)
    {
        if (context.Resources.Any())
            return;

        var organizationId = Guid.NewGuid();
        context.Organizations.Add(
            new Organization("Community Services", "Test organization"));

        context.Resources.AddRange(
            CreateResource("Alpha Food Pantry", "Fresh groceries", ResourceCategory.Food, organizationId, "Brooklyn", "NY"),
            CreateResource("Beta Legal Aid", "Legal assistance", ResourceCategory.LegalAid, organizationId, "Queens", "NY"),
            CreateResource("Delta Food Bank", "Food support", ResourceCategory.Food, organizationId, "Albany", "NY"),
            CreateResource("Epsilon Health Clinic", "Medical support", ResourceCategory.Healthcare, organizationId, "Brooklyn", "NY"),
            CreateResource("Gamma Housing Support", "Temporary shelter", ResourceCategory.Housing, organizationId, "Brooklyn", "CA"));

        context.SaveChanges();
    }

    private static Resource CreateResource(
        string name,
        string description,
        ResourceCategory category,
        Guid organizationId,
        string city,
        string state)
    {
        var resource = new Resource(name, description, category, organizationId);
        resource.UpdateDetails(
            name,
            description,
            category,
            address: null,
            city,
            state,
            postalCode: null,
            phoneNumber: null,
            websiteUrl: null);
        return resource;
    }
}
