using CommunityResource.Application.Features.Organizations.DTOs;
using CommunityResource.Application.Features.Organizations.Interfaces;
using CommunityResource.Domain.Entities;

namespace CommunityResource.Application.Features.Organizations.Services;

public class OrganizationService(IOrganizationRepository repository)
{
    public async Task<OrganizationDto> CreateAsync(
        CreateOrganizationRequest request,
        CancellationToken cancellationToken = default)
    {
        var entity = new Organization(request.Name, request.Description);

        await repository.AddAsync(entity, cancellationToken);

        return MapToDto(entity);
    }

    public async Task<OrganizationDto?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);

        return entity is null ? null : MapToDto(entity);
    }

    public async Task<IReadOnlyList<OrganizationDto>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var entities = await repository.GetAllAsync(cancellationToken);

        return entities.Select(MapToDto).ToList();
    }

    public async Task<OrganizationDto?> UpdateAsync(
        Guid id,
        UpdateOrganizationRequest request,
        CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);

        if (entity is null)
            return null;

        entity.UpdateDetails(request.Name, request.Description, request.WebsiteUrl, request.PhoneNumber, request.Address, request.City, request.State, request.PostalCode);

        await repository.UpdateAsync(entity, cancellationToken);

        return MapToDto(entity);
    }
    public async Task<bool> DeactivateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var entity = await repository.GetByIdAsync(id, cancellationToken);

        if (entity is null)
            return false;

        entity.Deactivate();

        await repository.UpdateAsync(entity, cancellationToken);

        return true;
    }

    private static OrganizationDto MapToDto(Organization entity)
    {
        return new OrganizationDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            WebsiteUrl = entity.WebsiteUrl,
            PhoneNumber = entity.PhoneNumber,
            Address = entity.Address,
            City = entity.City,
            State = entity.State,
            PostalCode = entity.PostalCode,
            IsActive = entity.IsActive,
            CreatedAtUtc = entity.CreatedAtUtc,
        };
    }
}

