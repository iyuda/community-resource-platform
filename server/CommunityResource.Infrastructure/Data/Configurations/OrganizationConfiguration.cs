using CommunityResource.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CommunityResource.Infrastructure.Data.Configurations;

public class OrganizationConfiguration
    : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable("Organizations");

        builder.HasKey(entity => entity.Id);

        builder.Property(entity => entity.Name)
            .HasMaxLength(200)
            .IsRequired();
        builder.Property(entity => entity.Description)
            .HasMaxLength(2000)
            .IsRequired();
        builder.Property(entity => entity.WebsiteUrl)
            .HasMaxLength(500);
        builder.Property(entity => entity.PhoneNumber)
            .HasMaxLength(30);
        builder.Property(entity => entity.Address)
            .HasMaxLength(300);
        builder.Property(entity => entity.City)
            .HasMaxLength(100);
        builder.Property(entity => entity.State)
            .HasMaxLength(100);
        builder.Property(entity => entity.PostalCode)
            .HasMaxLength(20);
    }
}

