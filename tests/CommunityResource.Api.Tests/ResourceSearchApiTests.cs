using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace CommunityResource.Api.Tests;

public sealed class ResourceSearchApiTests(
    ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    [Fact]
    public async Task Search_ByName_ReturnsMatchingResource()
    {
        var response = await client.GetAsync("/api/resources/search?searchTerm=Pantry");
        var result = await ReadResponse(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = Assert.Single(result.Items);
        Assert.Equal("Alpha Food Pantry", item.Name);
    }

    [Fact]
    public async Task Search_ByDescription_ReturnsMatchingResource()
    {
        var response = await client.GetAsync("/api/resources/search?searchTerm=Legal%20assistance");
        var result = await ReadResponse(response);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var item = Assert.Single(result.Items);
        Assert.Equal("Beta Legal Aid", item.Name);
    }

    [Fact]
    public async Task Search_ByCategory_ReturnsOnlyCategoryMatches()
    {
        var result = await GetResult("/api/resources/search?category=Food");

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.All(result.Items, item => Assert.Equal("Food", item.Category));
    }

    [Fact]
    public async Task Search_ByCityAndState_ReturnsOnlyLocationMatches()
    {
        var result = await GetResult("/api/resources/search?city=Brooklyn&state=NY");

        Assert.Equal(2, result.TotalCount);
        Assert.All(result.Items, item =>
        {
            Assert.Equal("Brooklyn", item.City);
            Assert.Equal("NY", item.State);
        });
    }

    [Fact]
    public async Task Search_WithCombinedFilters_ReturnsMatchingResource()
    {
        var result = await GetResult(
            "/api/resources/search?searchTerm=Food&category=Food&city=Brooklyn&state=NY");

        var item = Assert.Single(result.Items);
        Assert.Equal("Alpha Food Pantry", item.Name);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public async Task Search_WithPagination_ReturnsRequestedPageAndMetadata()
    {
        var result = await GetResult("/api/resources/search?page=2&pageSize=2");

        Assert.Equal(2, result.Page);
        Assert.Equal(2, result.PageSize);
        Assert.Equal(5, result.TotalCount);
        Assert.Equal(3, result.TotalPages);
        Assert.Equal(["Delta Food Bank", "Epsilon Health Clinic"],
            result.Items.Select(item => item.Name).ToArray());
    }

    [Fact]
    public async Task Search_WithNoMatches_ReturnsEmptyResult()
    {
        var result = await GetResult("/api/resources/search?searchTerm=NotFound");

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
    }

    [Theory]
    [InlineData("page=0&pageSize=10")]
    [InlineData("page=1&pageSize=0")]
    [InlineData("page=1&pageSize=101")]
    public async Task Search_WithInvalidPagination_ReturnsBadRequest(string query)
    {
        var response = await client.GetAsync($"/api/resources/search?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<SearchResponse> GetResult(string requestUri)
    {
        var response = await client.GetAsync(requestUri);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return await ReadResponse(response);
    }

    private static async Task<SearchResponse> ReadResponse(HttpResponseMessage response)
    {
        var result = await response.Content.ReadFromJsonAsync<SearchResponse>();
        return result ?? throw new InvalidOperationException("The search response body was empty.");
    }

    private sealed class SearchResponse
    {
        [JsonPropertyName("items")]
        public List<ResourceResponse> Items { get; set; } = [];

        [JsonPropertyName("page")]
        public int Page { get; set; }

        [JsonPropertyName("pageSize")]
        public int PageSize { get; set; }

        [JsonPropertyName("totalCount")]
        public int TotalCount { get; set; }

        [JsonPropertyName("totalPages")]
        public int TotalPages { get; set; }
    }

    private sealed class ResourceResponse
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? City { get; set; }
        public string? State { get; set; }
    }
}
