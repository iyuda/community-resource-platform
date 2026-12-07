using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace CommunityResource.Api.Tests;

public sealed class ValidationErrorHandlingApiTests(
    ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    [Fact]
    public async Task CreateOrganization_WithInvalidFields_ReturnsValidationProblemDetails()
    {
        var response = await client.PostAsJsonAsync(
            "/api/organizations/",
            new { Name = "", Description = "" });

        await AssertValidationProblem(response, "name", "description");
    }

    [Fact]
    public async Task UpdateOrganization_WithInvalidFields_ReturnsValidationProblemDetails()
    {
        var response = await client.PutAsJsonAsync(
            $"/api/organizations/{Guid.NewGuid()}",
            new { Name = "", Description = "" });

        await AssertValidationProblem(response, "name", "description");
    }

    [Fact]
    public async Task CreateResource_WithInvalidFields_ReturnsValidationProblemDetails()
    {
        var response = await client.PostAsJsonAsync(
            "/api/resources/",
            new
            {
                Name = "",
                Description = "",
                Category = 999,
                OrganizationId = Guid.Empty
            });

        await AssertValidationProblem(
            response,
            "name",
            "description",
            "category",
            "organizationId");
    }

    [Fact]
    public async Task UpdateResource_WithInvalidFields_ReturnsValidationProblemDetails()
    {
        var response = await client.PutAsJsonAsync(
            $"/api/resources/{Guid.NewGuid()}",
            new
            {
                Name = "",
                Description = "",
                Category = 999
            });

        await AssertValidationProblem(response, "name", "description", "category");
    }

    [Fact]
    public async Task CreateResource_WithMissingOrganization_ReturnsNotFoundProblemDetails()
    {
        var response = await client.PostAsJsonAsync(
            "/api/resources/",
            new
            {
                Name = "Resource Without Organization",
                Description = "Resource description",
                Category = 1,
                OrganizationId = Guid.NewGuid()
            });

        await AssertProblem(response, HttpStatusCode.NotFound, "Organization not found.");
    }

    [Theory]
    [InlineData("organizations", "get")]
    [InlineData("organizations", "put")]
    [InlineData("organizations", "delete")]
    [InlineData("resources", "get")]
    [InlineData("resources", "put")]
    [InlineData("resources", "delete")]
    public async Task MissingEntity_ReturnsNotFoundProblemDetails(
        string resourceType,
        string method)
    {
        var id = Guid.NewGuid();
        var request = new HttpRequestMessage(
            new HttpMethod(method),
            $"/api/{resourceType}/{id}");

        if (method.Equals("put", StringComparison.OrdinalIgnoreCase))
        {
            if (resourceType == "organizations")
            {
                request.Content = new StringContent(
                    "{\"Name\":\"Valid Name\",\"Description\":\"Valid description\"}",
                    Encoding.UTF8,
                    "application/json");
            }
            else
            {
                request.Content = new StringContent(
                    "{\"Name\":\"Valid Resource\",\"Description\":\"Valid description\",\"Category\":1}",
                    Encoding.UTF8,
                    "application/json");
            }
        }

        using (request)
        using (var response = await client.SendAsync(request))
        {
            var title = resourceType == "organizations"
                ? "Organization not found."
                : "Resource not found.";
            await AssertProblem(response, HttpStatusCode.NotFound, title);
        }
    }

    private static async Task AssertValidationProblem(
        HttpResponseMessage response,
        params string[] expectedFields)
    {
        await AssertProblem(
            response,
            HttpStatusCode.BadRequest,
            "One or more validation errors occurred.");

        using var document = await ReadProblem(response);
        var errors = document.RootElement.GetProperty("errors");
        foreach (var field in expectedFields)
        {
            var found = errors.EnumerateObject()
                .Any(property => string.Equals(
                    property.Name,
                    field,
                    StringComparison.OrdinalIgnoreCase));
            Assert.True(found, $"Missing validation error for {field}.");
        }
    }

    private static async Task AssertProblem(
        HttpResponseMessage response,
        HttpStatusCode expectedStatus,
        string expectedTitle)
    {
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        using var document = await ReadProblem(response);
        Assert.Equal((int)expectedStatus, document.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(expectedTitle, document.RootElement.GetProperty("title").GetString());
    }

    private static async Task<JsonDocument> ReadProblem(HttpResponseMessage response)
    {
        return JsonDocument.Parse(await response.Content.ReadAsStringAsync());
    }
}

public sealed class UnexpectedExceptionApiTests(
    ExceptionApiWebApplicationFactory factory)
    : IClassFixture<ExceptionApiWebApplicationFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    [Fact]
    public async Task UnexpectedException_ReturnsGenericProblemDetailsWithoutDetails()
    {
        var response = await client.GetAsync($"/api/resources/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal(
            "application/problem+json",
            response.Content.Headers.ContentType?.MediaType);

        using var document = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());
        Assert.Equal(500, document.RootElement.GetProperty("status").GetInt32());
        Assert.Equal(
            "An unexpected error occurred.",
            document.RootElement.GetProperty("title").GetString());
        Assert.False(document.RootElement.TryGetProperty("detail", out _));
    }
}
