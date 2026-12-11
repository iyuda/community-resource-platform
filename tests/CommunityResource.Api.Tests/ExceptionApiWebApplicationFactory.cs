using CommunityResource.Application.Features.Resources.DTOs;
using CommunityResource.Application.Features.Resources.Interfaces;
using CommunityResource.Domain.Entities;
using CommunityResource.Domain.Enums;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CommunityResource.Api.Tests;

public sealed class ExceptionApiWebApplicationFactory : ApiWebApplicationFactory
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        base.ConfigureWebHost(builder);
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<IResourceRepository>();
            services.AddScoped<IResourceRepository, ThrowingResourceRepository>();
        });
    }

    private sealed class ThrowingResourceRepository : IResourceRepository
    {
        public Task<Resource?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default) =>
            throw new InvalidOperationException("Test repository failure.");

        public Task<IReadOnlyList<Resource>> GetAllAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Resource>>([]);

        public Task<PagedResult<Resource>> SearchAsync(
            string? searchTerm,
            ResourceCategory? category,
            string? city,
            string? state,
            int page,
            int pageSize,
            CancellationToken cancellationToken = default) =>
            Task.FromResult(new PagedResult<Resource>([], page, pageSize, 0));

        public Task AddAsync(
            Resource resource,
            CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task UpdateAsync(
            Resource resource,
            CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
