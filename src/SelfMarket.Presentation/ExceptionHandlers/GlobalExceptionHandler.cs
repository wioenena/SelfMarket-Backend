using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using SelfMarket.Presentation.Wrappers;

namespace SelfMarket.Presentation.ExceptionHandlers;

internal sealed class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler {
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception,
        CancellationToken cancellationToken) {
        logger.LogError(exception, "Exception occurred: {Message}", exception.Message);
        Guid traceId = httpContext.Items["TraceId"] is Guid id ? id : Guid.Empty;
        string path = httpContext.Request.Path.Value ?? string.Empty;

        ApiResponse response;

        switch (exception) {
            // TODO: Check fluent validation.

            case UnauthorizedAccessException:
                response = ApiResponse.Unauthorized(traceId, path);
                break;

            default:
                response = ApiResponse.Fail("An unexpected error occurred.", HttpStatusCode.InternalServerError,
                    traceId, path);
                break;
        }

        httpContext.Response.ContentType = "application/json";
        httpContext.Response.StatusCode = (int)response.StatusCode;

        await httpContext.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}