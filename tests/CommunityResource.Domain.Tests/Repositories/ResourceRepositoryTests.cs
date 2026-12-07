using CommunityResource.Domain.Entities;
using CommunityResource.Domain.Enums;
using CommunityResource.Infrastructure.Data;
using CommunityResource.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace CommunityResource.Domain.Tests.Repositories;

public class ResourceRepositoryTests
{
    [Theory]
    [InlineData("Pantry", "Food Pantry")]
    [InlineData("legal assistance", "Legal Aid")]
    public async Task SearchAsync_MatchesNameOrDescription(
        string searchTerm,
        string expectedName)
    {
        await using var context = CreateContext();
        var organizationId = Guid.NewGuid();
        context.Resources.AddRange(
            CreateResource("Food Pantry", "Provides groceries.", ResourceCategory.Food, organizationId),
            CreateResource("Legal Aid", "Provides legal assistance.", ResourceCategory.LegalAid, organizationId));
        await context.SaveChangesAsync();
        var repository = new ResourceRepository(context);

        var result = await repository.SearchAsync(
            searchTerm,
            null,
            null,
            null,
            page: 1,
            pageSize: 10);

        var resource = Assert.Single(result.Items);
        Assert.Equal(expectedName, resource.Name);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task SearchAsync_FiltersByCategoryCityAndState()
    {
        await using var context = CreateContext();
        var organizationId = Guid.NewGuid();
        context.Resources.AddRange(
            CreateResource("Brooklyn Shelter", "Emergency housing.", ResourceCategory.Housing, organizationId, "Brooklyn", "NY"),
            CreateResource("Queens Shelter", "Emergency housing.", ResourceCategory.Housing, organizationId, "Queens", "NY"),
            CreateResource("Brooklyn Clinic", "Health services.", ResourceCategory.Healthcare, organizationId, "Brooklyn", "NY"));
        await context.SaveChangesAsync();
        var repository = new ResourceRepository(context);

        var result = await repository.SearchAsync(
            null,
            ResourceCategory.Housing,
            "Brooklyn",
            "NY",
            page: 1,
            pageSize: 10);

        var resource = Assert.Single(result.Items);
        Assert.Equal("Brooklyn Shelter", resource.Name);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task SearchAsync_PaginatesResultsAndReturnsTotalCount()
    {
        await using var context = CreateContext();
        var organizationId = Guid.NewGuid();
        context.Resources.AddRange(
            CreateResource("Alpha", "Description", ResourceCategory.Food, organizationId),
            CreateResource("Bravo", "Description", ResourceCategory.Food, organizationId),
            CreateResource("Charlie", "Description", ResourceCategory.Food, organizationId));
        await context.SaveChangesAsync();
        var repository = new ResourceRepository(context);

        var result = await repository.SearchAsync(
            null,
            null,
            null,
            null,
            page: 2,
            pageSize: 1);

        var resource = Assert.Single(result.Items);
        Assert.Equal("Bravo", resource.Name);
        Assert.Equal(2, result.Page);
        Assert.Equal(1, result.PageSize);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
    }

    [Fact]
    public async Task SearchAsync_WithNoMatches_ReturnsEmptyPage()
    {
        await using var context = CreateContext();
        var organizationId = Guid.NewGuid();
        context.Resources.Add(
            CreateResource("Food Pantry", "Provides groceries.", ResourceCategory.Food, organizationId));
        await context.SaveChangesAsync();
        var repository = new ResourceRepository(context);

        var result = await repository.SearchAsync(
            "does not exist",
            null,
            null,
            null,
            page: 1,
            pageSize: 10);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static Resource CreateResource(
        string name,
        string description,
        ResourceCategory category,
        Guid organizationId,
        string? city = null,
        string? state = null)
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
