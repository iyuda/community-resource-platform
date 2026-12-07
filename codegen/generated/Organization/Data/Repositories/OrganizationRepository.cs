using CommunityResource.Application.Features.Organizations.Interfaces;
using CommunityResource.Domain.Entities;
using CommunityResource.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CommunityResource.Infrastructure.Data.Repositories;

public class OrganizationRepository(ApplicationDbContext context)
    : IOrganizationRepository
{
    public async Task<Organization?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await context.Organizations
            .FirstOrDefaultAsync(
                entity => entity.Id == id,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Organization> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        return await context.Organizations
            .AsNoTracking()
            .Where(entity => entity.IsActive)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        Organization entity,
        CancellationToken cancellationToken = default)
    {
        await context.Organizations.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(
        Organization entity,
        CancellationToken cancellationToken = default)
    {
        context.Organizations.Update(entity);
        await context.SaveChangesAsync(cancellationToken);
    }
}


