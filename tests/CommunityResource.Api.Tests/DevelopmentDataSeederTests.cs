using CommunityResource.Domain.Entities;
using CommunityResource.Domain.Enums;
using CommunityResource.Infrastructure.Data;
using CommunityResource.Infrastructure.Data.Seeding;
using Microsoft.EntityFrameworkCore;

namespace CommunityResource.Api.Tests;

public sealed class DevelopmentDataSeederTests
{
    [Fact]
    public async Task SeedAsync_AddsExpectedOrganizationsAndResources()
    {
        await using var dbContext = CreateContext();
        var seeder = new DevelopmentDataSeeder(dbContext);

        var result = await seeder.SeedAsync();

        Assert.Equal(9, result.OrganizationsAdded);
        Assert.Equal(28, result.ResourcesAdded);
        Assert.Equal(9, await dbContext.Organizations.CountAsync());
        Assert.Equal(28, await dbContext.Resources.CountAsync());
    }

    [Fact]
    public async Task SeedAsync_IsIdempotent()
    {
        await using var dbContext = CreateContext();
        var seeder = new DevelopmentDataSeeder(dbContext);

        await seeder.SeedAsync();
        var secondResult = await seeder.SeedAsync();

        Assert.Equal(0, secondResult.OrganizationsAdded);
        Assert.Equal(0, secondResult.ResourcesAdded);
        Assert.Equal(9, await dbContext.Organizations.CountAsync());
        Assert.Equal(28, await dbContext.Resources.CountAsync());
    }

    [Fact]
    public async Task SeedAsync_PreservesExistingRecords()
    {
        await using var dbContext = CreateContext();
        var existingOrganization = new Organization("Existing organization", "Keep this organization.");
        existingOrganization.UpdateDetails(
            "Existing organization",
            "Keep this organization.",
            null,
            null,
            null,
            "Queens",
            "NY",
            null);
        existingOrganization.Deactivate();

        var existingResource = new Resource(
            "Existing resource",
            "Keep this resource.",
            ResourceCategory.Food,
            existingOrganization.Id);
        existingResource.Deactivate();

        dbContext.Organizations.Add(existingOrganization);
        dbContext.Resources.Add(existingResource);
        await dbContext.SaveChangesAsync();

        await new DevelopmentDataSeeder(dbContext).SeedAsync();

        var savedOrganization = await dbContext.Organizations
            .AsNoTracking()
            .SingleAsync(organization => organization.Id == existingOrganization.Id);
        var savedResource = await dbContext.Resources
            .AsNoTracking()
            .SingleAsync(resource => resource.Id == existingResource.Id);

        Assert.Equal("Existing organization", savedOrganization.Name);
        Assert.Equal("Queens", savedOrganization.City);
        Assert.False(savedOrganization.IsActive);
        Assert.Equal("Existing resource", savedResource.Name);
        Assert.False(savedResource.IsActive);
        Assert.Equal(10, await dbContext.Organizations.CountAsync());
        Assert.Equal(29, await dbContext.Resources.CountAsync());
    }

    [Fact]
    public async Task SeedAsync_ResourcesReferenceExistingOrganizationsAndUseDefinedCategories()
    {
        await using var dbContext = CreateContext();

        await new DevelopmentDataSeeder(dbContext).SeedAsync();

        var organizationIds = await dbContext.Organizations
            .Select(organization => organization.Id)
            .ToHashSetAsync();
        var resources = await dbContext.Resources.ToListAsync();

        Assert.All(resources, resource =>
        {
            Assert.Contains(resource.OrganizationId, organizationIds);
            Assert.True(Enum.IsDefined(resource.Category));
        });
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }
}
