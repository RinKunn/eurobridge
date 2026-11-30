using EuroBridge.Gateway.Service.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace EuroBridge.Gateway.Api.ExceptionHandling;

// The one place that maps business exceptions to RFC 7807 responses. Every new exception type gets a case here.
internal sealed class GatewayExceptionHandler(IProblemDetailsService problemDetailsService) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problemDetails = CreateProblemDetails(exception);
        if (problemDetails is null)
        {
            return false;
        }

        httpContext.Response.StatusCode = problemDetails.Status ?? StatusCodes.Status500InternalServerError;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problemDetails,
            Exception = exception,
        });
    }

    private static ProblemDetails? CreateProblemDetails(Exception exception) => exception switch
    {
        UnknownTokenException e => Create(StatusCodes.Status400BadRequest, "Unknown token", e.Message),
        InvalidTransferException e => new ValidationProblemDetails(new Dictionary<string, string[]>(e.Errors))
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Invalid transfer",
        },
        IdempotencyKeyConflictException e => Create(StatusCodes.Status409Conflict, "Idempotency-Key conflict", e.Message),
        TransferInProgressException e => Create(StatusCodes.Status409Conflict, "Transfer in progress", e.Message),
        // The node's own error text can expose infrastructure details, so it stays in the logs.
        ChainUnavailableException => Create(
            StatusCodes.Status424FailedDependency,
            "Ethereum node unavailable",
            "The Ethereum node call failed. Try again later."),
        _ => null,
    };

    private static ProblemDetails Create(int status, string title, string detail) =>
        new() { Status = status, Title = title, Detail = detail };
}
