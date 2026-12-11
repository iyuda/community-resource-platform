using CommunityResource.Domain.Enums;

namespace CommunityResource.Application.Features.Resources.DTOs;

public class CreateResourceRequest
{
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public ResourceCategory Category { get; set; }

    public Guid OrganizationId { get; set; }
}