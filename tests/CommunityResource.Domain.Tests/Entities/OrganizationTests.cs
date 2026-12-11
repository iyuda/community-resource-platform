using CommunityResource.Domain.Entities;

namespace CommunityResource.Domain.Tests.Entities;

public class OrganizationTests
{
    [Fact]
    public void Constructor_WithValidData_CreatesOrganization()
    {
        var before = DateTime.UtcNow;

        var organization = new Organization(
            "Brooklyn Community Center",
            "Provides community assistance.");

        var after = DateTime.UtcNow;

        Assert.NotEqual(Guid.Empty, organization.Id);
        Assert.Equal("Brooklyn Community Center", organization.Name);
        Assert.Equal("Provides community assistance.", organization.Description);
        Assert.True(organization.IsActive);
        Assert.InRange(organization.CreatedAtUtc, before, after);
    }

    [Fact]
    public void Constructor_WithEmptyName_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new Organization("", "Description"));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithEmptyDescription_ThrowsArgumentException()
    {
        var exception = Assert.Throws<ArgumentException>(() =>
            new Organization("Community Center", ""));

        Assert.Equal("description", exception.ParamName);
    }

    [Fact]
    public void Constructor_WithWhitespace_TrimsStringValues()
    {
        var organization = new Organization(
            "  Brooklyn Community Center  ",
            "  Provides community assistance.  ");

        Assert.Equal("Brooklyn Community Center", organization.Name);
        Assert.Equal("Provides community assistance.", organization.Description);
    }

    [Fact]
    public void UpdateDetails_WithValidValues_UpdatesProperties()
    {
        var organization = new Organization("Original", "Original description");

        organization.UpdateDetails(
            "Updated Name",
            "Updated Description",
            "https://example.com",
            "555-1234",
            "123 Main Street",
            "Brooklyn",
            "NY",
            "11214");

        Assert.Equal("Updated Name", organization.Name);
        Assert.Equal("Updated Description", organization.Description);
        Assert.Equal("https://example.com", organization.WebsiteUrl);
        Assert.Equal("555-1234", organization.PhoneNumber);
        Assert.Equal("123 Main Street", organization.Address);
        Assert.Equal("Brooklyn", organization.City);
        Assert.Equal("NY", organization.State);
        Assert.Equal("11214", organization.PostalCode);
    }

    [Fact]
    public void UpdateDetails_WithEmptyName_ThrowsArgumentException()
    {
        var organization = new Organization("Original", "Original description");

        var exception = Assert.Throws<ArgumentException>(() =>
            organization.UpdateDetails(
                "", "Updated Description", null, null, null, null, null, null));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void UpdateDetails_WithEmptyDescription_ThrowsArgumentException()
    {
        var organization = new Organization("Original", "Original description");

        var exception = Assert.Throws<ArgumentException>(() =>
            organization.UpdateDetails(
                "Updated Name", "", null, null, null, null, null, null));

        Assert.Equal("description", exception.ParamName);
    }

    [Fact]
    public void UpdateDetails_WithWhitespaceOptionalValues_SetsPropertiesToNull()
    {
        var organization = new Organization("Original", "Original description");

        organization.UpdateDetails(
            "Updated Name",
            "Updated Description",
            " ",
            "",
            "   ",
            null,
            " ",
            "");

        Assert.Null(organization.WebsiteUrl);
        Assert.Null(organization.PhoneNumber);
        Assert.Null(organization.Address);
        Assert.Null(organization.City);
        Assert.Null(organization.State);
        Assert.Null(organization.PostalCode);
    }

    [Fact]
    public void Deactivate_SetsIsActiveToFalse()
    {
        var organization = new Organization("Original", "Original description");

        organization.Deactivate();

        Assert.False(organization.IsActive);
    }
}
