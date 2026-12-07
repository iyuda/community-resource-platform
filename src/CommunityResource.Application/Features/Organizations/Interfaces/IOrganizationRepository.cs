using CommunityResource.Domain.Entities;

namespace CommunityResource.Application.Features.Organizations.Interfaces;

public interface IOrganizationRepository
{
    Task<Organization?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Organization>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Organization entity,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Organization entity,
        CancellationToken cancellationToken = default);
}

