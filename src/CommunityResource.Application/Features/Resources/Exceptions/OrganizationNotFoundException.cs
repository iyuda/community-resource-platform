namespace CommunityResource.Application.Features.Resources.Exceptions;

public sealed class OrganizationNotFoundException(Guid organizationId)
    : Exception($"Organization '{organizationId}' was not found.")
{
    public Guid OrganizationId { get; } = organizationId;
}
