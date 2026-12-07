using CommunityResource.Application.Features.Resources.DTOs;
using FluentValidation;

namespace CommunityResource.Application.Features.Resources.Validators;

public sealed class CreateResourceRequestValidator
    : AbstractValidator<CreateResourceRequest>
{
    public CreateResourceRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(200);
        RuleFor(request => request.Description)
            .NotEmpty()
            .MaximumLength(2000);
        RuleFor(request => request.Category)
            .IsInEnum();
        RuleFor(request => request.OrganizationId)
            .NotEmpty();
    }
}
