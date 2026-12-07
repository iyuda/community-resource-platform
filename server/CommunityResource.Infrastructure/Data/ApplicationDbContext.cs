using CommunityResource.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CommunityResource.Infrastructure.Data;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{
    public DbSet<Resource> Resources => Set<Resource>();

    public DbSet<Organization> Organizations => Set<Organization>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);

        modelBuilder.Entity<Resource>()
            .HasOne<Organization>()
            .WithMany()
            .HasForeignKey(resource => resource.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}