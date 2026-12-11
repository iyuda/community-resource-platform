using CommunityResource.Domain.Entities;
using Xunit;

namespace CommunityResource.Domain.Tests.Entities;

public class OrganizationTests
{
    [Fact]
    public void Constructor_WithValidValues_CreatesEntity()
    {
        var entity = new Organization("Test Name", "Test Description");

        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.True(entity.IsActive);
        Assert.Equal("Test Name", entity.Name);
        Assert.Equal("Test Description", entity.Description);
    }

    [Fact]
    public void Constructor_WithEmptyName_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new Organization("", "Test Description"));
    }

    [Fact]
    public void Constructor_WithEmptyDescription_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(
            () => new Organization("Test Name", ""));
    }

    [Fact]
    public void UpdateDetails_WithValidValues_UpdatesProperties()
    {
        var entity = new Organization("Test Name", "Test Description");

        entity.UpdateDetails("Updated Name", "Updated Description", "Updated WebsiteUrl", "Updated PhoneNumber", "Updated Address", "Updated City", "Updated State", "Updated PostalCode");

        Assert.Equal("Updated Name", entity.Name);
        Assert.Equal("Updated Description", entity.Description);
        Assert.Equal("Updated WebsiteUrl", entity.WebsiteUrl);
        Assert.Equal("Updated PhoneNumber", entity.PhoneNumber);
        Assert.Equal("Updated Address", entity.Address);
        Assert.Equal("Updated City", entity.City);
        Assert.Equal("Updated State", entity.State);
        Assert.Equal("Updated PostalCode", entity.PostalCode);
    }

    [Fact]
    public void UpdateDetails_WithEmptyName_ThrowsArgumentException()
    {
        var entity = new Organization("Test Name", "Test Description");

        Assert.Throws<ArgumentException>(
            () => entity.UpdateDetails("", "Updated Description", "Updated WebsiteUrl", "Updated PhoneNumber", "Updated Address", "Updated City", "Updated State", "Updated PostalCode"));
    }

    [Fact]
    public void UpdateDetails_WithEmptyDescription_ThrowsArgumentException()
    {
        var entity = new Organization("Test Name", "Test Description");

        Assert.Throws<ArgumentException>(
            () => entity.UpdateDetails("Updated Name", "", "Updated WebsiteUrl", "Updated PhoneNumber", "Updated Address", "Updated City", "Updated State", "Updated PostalCode"));
    }

    [Fact]
    public void Deactivate_SetsIsActiveToFalse()
    {
        var entity = new Organization("Test Name", "Test Description");

        entity.Deactivate();

        Assert.False(entity.IsActive);
    }

}

