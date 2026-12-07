using CommunityResource.Application.Features.Resources.DTOs;
using CommunityResource.Application.Features.Resources.Exceptions;
using CommunityResource.Application.Features.Resources.Interfaces;
using CommunityResource.Application.Features.Organizations.Interfaces;
using CommunityResource.Domain.Entities;
using CommunityResource.Domain.Enums;

namespace CommunityResource.Application.Features.Resources.Services;

public class ResourceService(
    IResourceRepository resourceRepository,
    IOrganizationRepository organizationRepository)
{
    public async Task<ResourceDto> CreateAsync(
        CreateResourceRequest request,
        CancellationToken cancellationToken = default)
    {
        var organization = await organizationRepository.GetByIdAsync(
            request.OrganizationId,
            cancellationToken);

        if (organization is null)
            throw new OrganizationNotFoundException(request.OrganizationId);

        var resource = new Resource(
            request.Name,
            request.Description,
            request.Category,
            request.OrganizationId);

        await resourceRepository.AddAsync(resource, cancellationToken);

        return MapToDto(resource);
    }

    public async Task<ResourceDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var resource = await resourceRepository.GetByIdAsync(
            id, cancellationToken);

        return resource is null ? null : MapToDto(resource);
    }

    public async Task<IReadOnlyList<ResourceDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var resources = await resourceRepository.GetAllAsync(
            cancellationToken);

        return resources.Select(MapToDto).ToList();
    }

    public async Task<PagedResult<ResourceDto>> SearchAsync(
        string? searchTerm,
        ResourceCategory? category,
        string? city,
        string? state,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
            throw new ArgumentOutOfRangeException(nameof(page), "Page must be greater than or equal to 1.");

        if (pageSize is < 1 or > 100)
            throw new ArgumentOutOfRangeException(nameof(pageSize), "Page size must be between 1 and 100.");

        var result = await resourceRepository.SearchAsync(
            searchTerm,
            category,
            city,
            state,
            page,
            pageSize,
            cancellationToken);

        return new PagedResult<ResourceDto>(
            result.Items.Select(MapToDto).ToList(),
            result.Page,
            result.PageSize,
            result.TotalCount);
    }
    public async Task<bool> UpdateAsync(
        Guid id,
        UpdateResourceRequest request,
        CancellationToken cancellationToken = default)
    {
        var resource = await resourceRepository.GetByIdAsync(
            id, cancellationToken);

        if (resource is null)
            return false;

        resource.UpdateDetails(
            request.Name,
            request.Description,
            request.Category,
            request.Address,
            request.City,
            request.State,
            request.PostalCode,
            request.PhoneNumber,
            request.WebsiteUrl);

        await resourceRepository.UpdateAsync(resource, cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var resource = await resourceRepository.GetByIdAsync(
            id, cancellationToken);

        if (resource is null)
            return false;

        resource.Deactivate();

        await resourceRepository.UpdateAsync(resource, cancellationToken);

        return true;
    }

    private static ResourceDto MapToDto(Resource resource)
    {
        return new ResourceDto
        {
            Id = resource.Id,
            Name = resource.Name,
            Description = resource.Description,
            Category = resource.Category.ToString(),
            OrganizationId = resource.OrganizationId,
            Address = resource.Address,
            City = resource.City,
            State = resource.State,
            PostalCode = resource.PostalCode,
            PhoneNumber = resource.PhoneNumber,
            WebsiteUrl = resource.WebsiteUrl,
            IsActive = resource.IsActive
        };
    }
}

