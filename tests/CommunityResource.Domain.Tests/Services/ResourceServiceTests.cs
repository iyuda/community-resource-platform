using CommunityResource.Application.Features.Organizations.Interfaces;
using CommunityResource.Application.Features.Resources.DTOs;
using CommunityResource.Application.Features.Resources.Interfaces;
using CommunityResource.Application.Features.Resources.Services;
using CommunityResource.Domain.Entities;
using CommunityResource.Domain.Enums;

namespace CommunityResource.Domain.Tests.Services;

public class ResourceServiceTests
{
    [Fact]
    public async Task SearchAsync_ForwardsFiltersAndPagination_ReturnsPagedDtoResult()
    {
        var resource = new Resource(
            "Food Pantry",
            "Provides groceries.",
            ResourceCategory.Food,
            Guid.NewGuid());
        var repository = new FakeResourceRepository
        {
            SearchResult = new PagedResult<Resource>(
                [resource],
                page: 2,
                pageSize: 1,
                totalCount: 3)
        };
        var service = new ResourceService(
            repository,
            new FakeOrganizationRepository());

        var result = await service.SearchAsync(
            "food",
            ResourceCategory.Food,
            "Brooklyn",
            "NY",
            page: 2,
            pageSize: 1);

        Assert.Single(result.Items);
        Assert.Equal(resource.Id, result.Items[0].Id);
        Assert.Equal(2, result.Page);
        Assert.Equal(1, result.PageSize);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal("food", repository.SearchTerm);
        Assert.Equal(ResourceCategory.Food, repository.Category);
        Assert.Equal("Brooklyn", repository.City);
        Assert.Equal("NY", repository.State);
        Assert.Equal(2, repository.Page);
        Assert.Equal(1, repository.PageSize);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task SearchAsync_WithInvalidPagination_ThrowsArgumentOutOfRangeException(
        int page,
        int pageSize)
    {
        var service = new ResourceService(
            new FakeResourceRepository(),
            new FakeOrganizationRepository());

        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(() =>
            service.SearchAsync(null, null, null, null, page, pageSize));
    }

    private sealed class FakeResourceRepository : IResourceRepository
    {
        public PagedResult<Resource> SearchResult { get; set; } =
            new([], 1, 10, 0);

        public string? SearchTerm { get; private set; }
        public ResourceCategory? Category { get; private set; }
        public string? City { get; private set; }
        public string? State { get; private set; }
        public int Page { get; private set; }
        public int PageSize { get; private set; }

        public Task<Resource?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<Resource?>(null);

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
            CancellationToken cancellationToken = default)
        {
            SearchTerm = searchTerm;
            Category = category;
            City = city;
            State = state;
            Page = page;
            PageSize = pageSize;
            return Task.FromResult(SearchResult);
        }

        public Task AddAsync(
            Resource resource,
            CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task UpdateAsync(
            Resource resource,
            CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }

    private sealed class FakeOrganizationRepository : IOrganizationRepository
    {
        public Task<Organization?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default) =>
            Task.FromResult<Organization?>(null);

        public Task<IReadOnlyList<Organization>> GetAllAsync(
            CancellationToken cancellationToken = default) =>
            Task.FromResult<IReadOnlyList<Organization>>([]);

        public Task AddAsync(
            Organization entity,
            CancellationToken cancellationToken = default) =>
            Task.CompletedTask;

        public Task UpdateAsync(
            Organization entity,
            CancellationToken cancellationToken = default) =>
            Task.CompletedTask;
    }
}
