using CommunityResource.Application.Features.Resources.DTOs;
using CommunityResource.Application.Features.Resources.Interfaces;
using CommunityResource.Domain.Entities;
using CommunityResource.Domain.Enums;
using CommunityResource.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CommunityResource.Infrastructure.Data.Repositories;

public class ResourceRepository(ApplicationDbContext context)
    : IResourceRepository
{
    public async Task<Resource?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await context.Resources
            .FirstOrDefaultAsync(
                resource => resource.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Resource>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Resources
            .AsNoTracking()
            .Where(resource => resource.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedResult<Resource>> SearchAsync(
        string? searchTerm,
        ResourceCategory? category,
        string? city,
        string? state,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = context.Resources
            .AsNoTracking()
            .Where(resource => resource.IsActive);

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.Trim();

            query = query.Where(resource =>
                resource.Name.Contains(term) ||
                resource.Description.Contains(term));
        }

        if (category.HasValue)
        {
            query = query.Where(resource =>
                resource.Category == category.Value);
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            var cityFilter = city.Trim();

            query = query.Where(resource =>
                resource.City == cityFilter);
        }

        if (!string.IsNullOrWhiteSpace(state))
        {
            var stateFilter = state.Trim();

            query = query.Where(resource =>
                resource.State == stateFilter);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var resources = await query
            .OrderBy(resource => resource.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Resource>(
            resources,
            page,
            pageSize,
            totalCount);
    }

    public async Task AddAsync(
        Resource resource,
        CancellationToken cancellationToken = default)
    {
        await context.Resources.AddAsync(resource, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Resource resource,
        CancellationToken cancellationToken = default)
    {
        context.Resources.Update(resource);
        await context.SaveChangesAsync(cancellationToken);
    }
}
