using CommunityResource.Application.Features.Resources.Exceptions;
using Microsoft.AspNetCore.Diagnostics;

namespace CommunityResource.Api.Errors;

public sealed class ApiExceptionHandler(
    ILogger<ApiExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is OrganizationNotFoundException)
        {
            await Results.Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Organization not found.",
                type: "https://httpstatuses.com/404")
                .ExecuteAsync(httpContext);

            return true;
        }

        logger.LogError(exception, "An unexpected error occurred.");

        await Results.Problem(
            statusCode: StatusCodes.Status500InternalServerError,
            title: "An unexpected error occurred.",
            type: "https://httpstatuses.com/500")
            .ExecuteAsync(httpContext);

        return true;
    }
}
