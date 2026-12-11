using CommunityResource.Application.Features.Benefits.Services;
using CommunityResource.Application.Features.Organizations.Services;
using CommunityResource.Application.Features.Organizations.Validators;
using CommunityResource.Application.Features.Resources.Services;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityResource.Application.DependencyInjection;

public static class ApplicationServiceRegistration
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<ResourceService>();
        services.AddScoped<OrganizationService>();
        services.AddScoped<BenefitService>();

        services.AddValidatorsFromAssemblyContaining<CreateOrganizationRequestValidator>();

        return services;
    }
}
