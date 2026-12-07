using CommunityResource.Application.Features.Resources.DTOs;
using CommunityResource.Domain.Entities;
using CommunityResource.Domain.Enums;

namespace CommunityResource.Application.Features.Resources.Interfaces;

public interface IResourceRepository
{
    Task<Resource?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Resource>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task<PagedResult<Resource>> SearchAsync(
        string? searchTerm,
        ResourceCategory? category,
        string? city,
        string? state,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    Task AddAsync(
        Resource resource,
        CancellationToken cancellationToken = default);

    Task UpdateAsync(
        Resource resource,
        CancellationToken cancellationToken = default);

}