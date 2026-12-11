using CommunityResource.Domain.Enums;

namespace CommunityResource.Application.Features.Resources.DTOs;

public class UpdateResourceRequest
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ResourceCategory Category { get; set; }

    public string? Address { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? PostalCode { get; set; }

    public string? PhoneNumber { get; set; }

    public string? WebsiteUrl { get; set; }
}