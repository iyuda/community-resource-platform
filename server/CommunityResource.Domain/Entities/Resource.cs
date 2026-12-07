using CommunityResource.Domain.Enums;

namespace CommunityResource.Domain.Entities;

public class Resource
{
    public Guid Id { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public ResourceCategory Category { get; private set; }

    public Guid OrganizationId { get; private set; }

    public string? Address { get; private set; }

    public string? City { get; private set; }

    public string? State { get; private set; }

    public string? PostalCode { get; private set; }

    public string? PhoneNumber { get; private set; }

    public string? WebsiteUrl { get; private set; }

    public bool IsActive { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Resource()
    {
    }

    public Resource(
        string name,
        string description,
        ResourceCategory category,
        Guid organizationId)
    {
        Validate(name, description, category, organizationId);

        Id = Guid.NewGuid();
        Name = name.Trim();
        Description = description.Trim();
        Category = category;
        OrganizationId = organizationId;
        IsActive = true;
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void UpdateDetails(
        string name,
        string description,
        ResourceCategory category,
        string? address,
        string? city,
        string? state,
        string? postalCode,
        string? phoneNumber,
        string? websiteUrl)
    {
        Validate(name, description, category, OrganizationId);

        Name = name.Trim();
        Description = description.Trim();
        Category = category;
        Address = NormalizeOptional(address);
        City = NormalizeOptional(city);
        State = NormalizeOptional(state);
        PostalCode = NormalizeOptional(postalCode);
        PhoneNumber = NormalizeOptional(phoneNumber);
        WebsiteUrl = NormalizeOptional(websiteUrl);
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    private static void Validate(
        string name,
        string description,
        ResourceCategory category,
        Guid organizationId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Resource name is required.", nameof(name));

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.", nameof(description));

        if (!Enum.IsDefined(category))
            throw new ArgumentException("Invalid resource category.", nameof(category));

        if (organizationId == Guid.Empty)
            throw new ArgumentException("Organization ID is required.", nameof(organizationId));
    }

    private static string? NormalizeOptional(string? value)
    {
        return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
    }
}