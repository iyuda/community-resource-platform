using CommunityResource.Application.Features.Resources.DTOs;
using FluentValidation;

namespace CommunityResource.Application.Features.Resources.Validators;

public sealed class UpdateResourceRequestValidator
    : AbstractValidator<UpdateResourceRequest>
{
    public UpdateResourceRequestValidator()
    {
        RuleFor(request => request.Name)
            .NotEmpty()
            .MaximumLength(200);
        RuleFor(request => request.Description)
            .NotEmpty()
            .MaximumLength(2000);
        RuleFor(request => request.Category)
            .IsInEnum();
        RuleFor(request => request.Address)
            .MaximumLength(300);
        RuleFor(request => request.City)
            .MaximumLength(100);
        RuleFor(request => request.State)
            .MaximumLength(100);
        RuleFor(request => request.PostalCode)
            .MaximumLength(20);
        RuleFor(request => request.PhoneNumber)
            .MaximumLength(30);
        RuleFor(request => request.WebsiteUrl)
            .MaximumLength(500);
    }
}
