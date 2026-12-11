using System.Net;
using System.Net.Http.Json;
using CommunityResource.Application.Features.Organizations.DTOs;

namespace CommunityResource.Api.Tests;

public sealed class OrganizationCrudApiTests(
    ApiWebApplicationFactory factory)
    : IClassFixture<ApiWebApplicationFactory>
{
    private readonly HttpClient client = factory.CreateClient();

    [Fact]
    public async Task CreateOrganization_ReturnsCreatedOrganization()
    {
        var response = await CreateOrganization("Create Organization");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var organization = await ReadOrganization(response);
        Assert.NotEqual(Guid.Empty, organization.Id);
        Assert.Equal("Create Organization", organization.Name);
        Assert.Equal("Organization description", organization.Description);
        Assert.True(organization.IsActive);
    }

    [Fact]
    public async Task GetOrganizationById_ReturnsOrganization()
    {
        var created = await CreateOrganizationAndRead("Get Organization");

        var response = await client.GetAsync($"/api/organizations/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var organization = await ReadOrganization(response);
        Assert.Equal(created.Id, organization.Id);
        Assert.Equal(created.Name, organization.Name);
    }

    [Fact]
    public async Task GetOrganizations_ReturnsCreatedOrganization()
    {
        var created = await CreateOrganizationAndRead("List Organization");

        var response = await client.GetAsync("/api/organizations/");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var organizations = await response.Content.ReadFromJsonAsync<List<OrganizationDto>>();
        Assert.NotNull(organizations);
        Assert.Contains(organizations, organization => organization.Id == created.Id);
    }

    [Fact]
    public async Task UpdateOrganization_ReturnsUpdatedOrganization()
    {
        var created = await CreateOrganizationAndRead("Organization Before Update");
        var request = new
        {
            Name = "Organization After Update",
            Description = "Updated organization description",
            WebsiteUrl = "https://updated.example.org",
            PhoneNumber = "555-0100",
            Address = "123 Main Street",
            City = "Brooklyn",
            State = "NY",
            PostalCode = "11201"
        };

        var response = await client.PutAsJsonAsync(
            $"/api/organizations/{created.Id}",
            request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var organization = await ReadOrganization(response);
        Assert.Equal("Organization After Update", organization.Name);
        Assert.Equal("Updated organization description", organization.Description);
        Assert.Equal("Brooklyn", organization.City);
        Assert.Equal("NY", organization.State);
        Assert.Equal("https://updated.example.org", organization.WebsiteUrl);
    }

    [Fact]
    public async Task DeleteOrganization_DeactivatesOrganization()
    {
        var created = await CreateOrganizationAndRead("Organization To Deactivate");

        var deleteResponse = await client.DeleteAsync($"/api/organizations/{created.Id}");
        var getResponse = await client.GetAsync($"/api/organizations/{created.Id}");

        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var organization = await ReadOrganization(getResponse);
        Assert.False(organization.IsActive);
    }

    private async Task<HttpResponseMessage> CreateOrganization(
        string name)
    {
        return await client.PostAsJsonAsync(
            "/api/organizations/",
            new
            {
                Name = name,
                Description = "Organization description"
            });
    }

    private async Task<OrganizationDto> CreateOrganizationAndRead(
        string name)
    {
        var response = await CreateOrganization(name);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return await ReadOrganization(response);
    }

    private static async Task<OrganizationDto> ReadOrganization(
        HttpResponseMessage response)
    {
        var organization = await response.Content.ReadFromJsonAsync<OrganizationDto>();
        return organization ?? throw new InvalidOperationException(
            "The organization response body was empty.");
    }
}
