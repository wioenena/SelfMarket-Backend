using SelfMarket.Presentation.Wrappers;

namespace SelfMarket.Presentation.Middlewares;

internal sealed class StrictLowercaseMiddleware : IMiddleware {
    public async Task InvokeAsync(HttpContext context, RequestDelegate next) {
        string? path = context.Request.Path.Value;

        if (!string.IsNullOrEmpty(path) && path.Any(char.IsUpper)) {
            Guid traceId = context.Items["TraceId"] is Guid id ? id : Guid.Empty;

            ApiResponse response = ApiResponse.NotFound(traceId, path,
                "Endpoint not found. Please ensure the URL path is strictly lowercase.");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)response.StatusCode;

            await context.Response.WriteAsJsonAsync(response);
            return;
        }

        await next(context);
    }
}