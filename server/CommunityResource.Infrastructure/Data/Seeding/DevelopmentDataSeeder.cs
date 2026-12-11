using CommunityResource.Domain.Entities;
using CommunityResource.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CommunityResource.Infrastructure.Data.Seeding;

public sealed class DevelopmentDataSeeder(ApplicationDbContext dbContext)
{
    public async Task<DevelopmentSeedResult> SeedAsync(CancellationToken cancellationToken = default)
    {
        if (!dbContext.Database.IsRelational())
        {
            return await InsertMissingDataAsync(cancellationToken);
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        var result = await InsertMissingDataAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return result;
    }

    private async Task<DevelopmentSeedResult> InsertMissingDataAsync(CancellationToken cancellationToken)
    {
        var organizationIds = DevelopmentSeedData.Organizations
            .Select(organization => organization.Id)
            .ToArray();
        var existingOrganizationIds = await dbContext.Organizations
            .Where(organization => organizationIds.Contains(organization.Id))
            .Select(organization => organization.Id)
            .ToHashSetAsync(cancellationToken);

        var organizationsAdded = 0;
        foreach (var seed in DevelopmentSeedData.Organizations)
        {
            if (existingOrganizationIds.Contains(seed.Id))
            {
                continue;
            }

            var organization = new Organization(seed.Name, seed.Description);
            dbContext.Entry(organization).Property(entity => entity.Id).CurrentValue = seed.Id;
            organization.UpdateDetails(
                seed.Name,
                seed.Description,
                seed.WebsiteUrl,
                null,
                seed.Address,
                seed.City,
                seed.State,
                seed.PostalCode);
            dbContext.Organizations.Add(organization);
            organizationsAdded++;
        }

        if (organizationsAdded > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var resourceIds = DevelopmentSeedData.Resources
            .Select(resource => resource.Id)
            .ToArray();
        var existingResourceIds = await dbContext.Resources
            .Where(resource => resourceIds.Contains(resource.Id))
            .Select(resource => resource.Id)
            .ToHashSetAsync(cancellationToken);

        var resourcesAdded = 0;
        foreach (var seed in DevelopmentSeedData.Resources)
        {
            if (existingResourceIds.Contains(seed.Id))
            {
                continue;
            }

            var resource = new Resource(
                seed.Name,
                seed.Description,
                seed.Category,
                seed.OrganizationId);
            dbContext.Entry(resource).Property(entity => entity.Id).CurrentValue = seed.Id;
            resource.UpdateDetails(
                seed.Name,
                seed.Description,
                seed.Category,
                seed.Address,
                seed.City,
                seed.State,
                seed.PostalCode,
                null,
                seed.WebsiteUrl);
            dbContext.Resources.Add(resource);
            resourcesAdded++;
        }

        if (resourcesAdded > 0)
        {
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        return new DevelopmentSeedResult(organizationsAdded, resourcesAdded);
    }
}

public sealed record DevelopmentSeedResult(int OrganizationsAdded, int ResourcesAdded);
