using FluentValidation;

namespace CommunityResource.Api.Validation;

public static class ValidationEndpointExtensions
{
    public static RouteHandlerBuilder AddValidation<TRequest>(
        this RouteHandlerBuilder builder)
        where TRequest : class
    {
        return builder.AddEndpointFilterFactory((_, next) =>
        {
            return async invocationContext =>
            {
                var request = invocationContext.Arguments
                    .OfType<TRequest>()
                    .FirstOrDefault();

                if (request is null)
                    return await next(invocationContext);

                var validator = invocationContext.HttpContext.RequestServices
                    .GetRequiredService<IValidator<TRequest>>();
                var validationResult = await validator.ValidateAsync(
                    request,
                    invocationContext.HttpContext.RequestAborted);

                if (validationResult.IsValid)
                    return await next(invocationContext);

                var errors = validationResult.Errors
                    .GroupBy(error => error.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group
                            .Select(error => error.ErrorMessage)
                            .Distinct()
                            .ToArray());

                return Results.ValidationProblem(
                    errors,
                    statusCode: StatusCodes.Status400BadRequest,
                    title: "One or more validation errors occurred.");
            };
        });
    }
}
