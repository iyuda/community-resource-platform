using FluentValidation;
using CommunityResource.Application.Features.Organizations.DTOs;

namespace CommunityResource.Application.Features.Organizations.Validators;

public class CreateOrganizationRequestValidator : AbstractValidator<CreateOrganizationRequest>
{
    public CreateOrganizationRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty();
        RuleFor(x => x.Name).MaximumLength(200);
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.Description).MaximumLength(2000);
    }
}

