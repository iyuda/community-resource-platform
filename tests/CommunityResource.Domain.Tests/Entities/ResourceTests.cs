using CommunityResource.Domain.Entities;
using CommunityResource.Domain.Enums;

namespace CommunityResource.Domain.Tests.Entities;

public class ResourceTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesResource()
    {
        // Arrange
        var organizationId = Guid.NewGuid();

        // Act
        var resource = new Resource(
            "Food Pantry",
            "Provides free groceries.",
            ResourceCategory.Food,
            organizationId);

        // Assert
        Assert.NotEqual(Guid.Empty, resource.Id);
        Assert.Equal("Food Pantry", resource.Name);
        Assert.Equal("Provides free groceries.", resource.Description);
        Assert.Equal(ResourceCategory.Food, resource.Category);
        Assert.Equal(organizationId, resource.OrganizationId);
        Assert.True(resource.IsActive);
        Assert.True(resource.CreatedAtUtc <= DateTime.UtcNow);
    }

    [Fact]
    public void Constructor_WithEmptyName_ThrowsArgumentException()
    {
        var organizationId = Guid.NewGuid();

        var exception = Assert.Throws<ArgumentException>(() =>
            new Resource("", "Description", ResourceCategory.Food, organizationId));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithEmptyDescription_ThrowsArgumentException()
    {
        var organizationId = Guid.NewGuid();

        var exception = Assert.Throws<ArgumentException>(() =>
            new Resource("Food Pantry", "", ResourceCategory.Food, organizationId));

        Assert.Equal("description", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithInvalidCategory_ThrowsArgumentException()
    {
        var organizationId = Guid.NewGuid();

        var exception = Assert.Throws<ArgumentException>(() =>
            new Resource("Food Pantry", "Description", (ResourceCategory)999, organizationId));

        Assert.Equal("category", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithEmptyOrganizationId_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new Resource("Food Pantry", "Description", ResourceCategory.Food, Guid.Empty));

        Assert.Equal("organizationId", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithWhitespace_TrimsStringValues()
    {
        var organizationId = Guid.NewGuid();

        var resource = new Resource(
            "  Food Pantry  ",
            "  Provides groceries.  ",
            ResourceCategory.Food,
            organizationId);

        Assert.Equal("Food Pantry", resource.Name);
        Assert.Equal("Provides groceries.", resource.Description);
        Assert.Equal(ResourceCategory.Food, resource.Category);
        Assert.Equal(organizationId, resource.OrganizationId);
    }
    [Fact]
    public void UpdateDetails_WithValidData_UpdatesResource()
    {
        var organizationId = Guid.NewGuid();

        var resource = new Resource(
            "Food Pantry",
            "Provides groceries.",
            ResourceCategory.Food,
            organizationId);

        resource.UpdateDetails(
            "Community Food Center",
            "Provides free groceries and meals.",
            ResourceCategory.Food,
            "123 Main Street",
            "Brooklyn",
            "NY",
            "11214",
            "718-555-1234",
            "https://example.org");

        Assert.Equal("Community Food Center", resource.Name);
        Assert.Equal("Provides free groceries and meals.", resource.Description);
        Assert.Equal("123 Main Street", resource.Address);
        Assert.Equal("Brooklyn", resource.City);
        Assert.Equal("NY", resource.State);
        Assert.Equal("11214", resource.PostalCode);
        Assert.Equal("718-555-1234", resource.PhoneNumber);
        Assert.Equal("https://example.org", resource.WebsiteUrl);
        Assert.Equal(organizationId, resource.OrganizationId);
        Assert.True(resource.IsActive);
    }

    [Fact]
    public void UpdateDetails_WithEmptyName_ThrowsArgumentException()
    {
        var resource = new Resource(
            "Food Pantry",
            "Provides groceries.",
            ResourceCategory.Food,
            Guid.NewGuid());

        Assert.Throws<ArgumentException>(() =>
            resource.UpdateDetails(
                "",
                "Updated description",
                ResourceCategory.Food,
                null, null, null, null, null, null));
    }

    [Fact]
    public void Deactivate_SetsIsActiveToFalse()
    {
        var resource = new Resource(
            "Food Pantry",
            "Provides groceries.",
            ResourceCategory.Food,
            Guid.NewGuid());

        resource.Deactivate();

        Assert.False(resource.IsActive);
    }
}