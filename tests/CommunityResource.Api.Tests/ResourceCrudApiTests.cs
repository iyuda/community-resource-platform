using System.Net;
using System.Net.Http.Json;
using CommunityResource.Application.Features.Organizations.DTOs;
using CommunityResource.Application.Features.Resources.DTOs;

namespace CommunityResource.Api.Tests;

public sealed class ResourceCrudApiTests(
    ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    [Fact]
    public async Task CreateResource_WithOrganization_ReturnsResourceWithValidOrganizationReference()
    {
        var organization = await CreateOrganization("Resource Organization");
        var response = await CreateResource(organization.Id, "Created Resource");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var resource = await ReadResource(response);
        Assert.NotEqual(Guid.Empty, resource.Id);
        Assert.Equal("Created Resource", resource.Name);
        Assert.Equal(organization.Id, resource.OrganizationId);

        var organizationResponse = await client.GetAsync(
            $"/api/organizations/{resource.OrganizationId}");
        Assert.Equal(HttpStatusCode.OK, organizationResponse.StatusCode);
        var referencedOrganization = await ReadOrganization(organizationResponse);
        Assert.Equal(organization.Id, referencedOrganization.Id);
    }

    [Fact]
    public async Task GetResourceById_ReturnsCreatedResource()
    {
        var organization = await CreateOrganization("Get Resource Organization");
        var created = await CreateResourceAndRead(organization.Id, "Resource To Retrieve");

        var response = await client.GetAsync($"/api/resources/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var resource = await ReadResource(response);
        Assert.Equal(created.Id, resource.Id);
        Assert.Equal(created.Name, resource.Name);
        Assert.Equal(organization.Id, resource.OrganizationId);
    }

    [Fact]
    public async Task UpdateResource_ReturnsNoContentAndPersistsChanges()
    {
        var organization = await CreateOrganization("Update Resource Organization");
        var created = await CreateResourceAndRead(organization.Id, "Resource Before Update");
        var request = new
        {
            Name = "Resource After Update",
            Description = "Updated resource description",
            Category = 4,
            Address = "123 Main Street",
            City = "Brooklyn",
            State = "NY",
            PostalCode = "11201",
            PhoneNumber = "555-0101",
            WebsiteUrl = "https://resource.example.org"
        };

        var updateResponse = await client.PutAsJsonAsync(
            $"/api/resources/{created.Id}",
            request);
        var getResponse = await client.GetAsync($"/api/resources/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var resource = await ReadResource(getResponse);
        Assert.Equal("Resource After Update", resource.Name);
        Assert.Equal("Updated resource description", resource.Description);
        Assert.Equal("Housing", resource.Category);
        Assert.Equal("Brooklyn", resource.City);
        Assert.Equal("NY", resource.State);
        Assert.Equal(organization.Id, resource.OrganizationId);
    }

    [Fact]
    public async Task DeleteResource_DeactivatesResource()
    {
        var organization = await CreateOrganization("Delete Resource Organization");
        var created = await CreateResourceAndRead(organization.Id, "Resource To Deactivate");

        var deleteResponse = await client.DeleteAsync($"/api/resources/{created.Id}");
        var getResponse = await client.GetAsync($"/api/resources/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var resource = await ReadResource(getResponse);
        Assert.False(resource.IsActive);
        Assert.Equal(organization.Id, resource.OrganizationId);
    }

    private async Task<OrganizationDto> CreateOrganization(string name)
    {
        var response = await client.PostAsJsonAsync(
            "/api/organizations/",
            new
            {
                Name = name,
                Description = "Organization description"
            });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await ReadOrganization(response);
    }

    private async Task<HttpResponseMessage> CreateResource(
        Guid organizationId,
        string name)
    {
        return await client.PostAsJsonAsync(
            "/api/resources/",
            new
            {
                Name = name,
                Description = "Resource description",
                Category = 1,
                OrganizationId = organizationId
            });
    }

    private async Task<ResourceDto> CreateResourceAndRead(
        Guid organizationId,
        string name)
    {
        var response = await CreateResource(organizationId, name);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await ReadResource(response);
    }

    private static async Task<OrganizationDto> ReadOrganization(
        HttpResponseMessage response)
    {
        var organization = await response.Content.ReadFromJsonAsync<OrganizationDto>();
        return organization ?? throw new InvalidOperationException(
            "The organization response body was empty.");
    }

    private static async Task<ResourceDto> ReadResource(
        HttpResponseMessage response)
    {
        var resource = await response.Content.ReadFromJsonAsync<ResourceDto>();
        return resource ?? throw new InvalidOperationException(
            "The resource response body was empty.");
    }
}
