using Microsoft.Extensions.Primitives;

namespace SelfMarket.Presentation.Middlewares;

internal sealed class TraceIdMiddleware : IMiddleware {
    public async Task InvokeAsync(HttpContext context, RequestDelegate next) {
        Guid traceId = Guid.CreateVersion7();
        context.Items["TraceId"] = traceId;
        context.Response.OnStarting(() => {
            context.Response.Headers["X-Trace-Id"] = new StringValues(traceId.ToString());
            return Task.CompletedTask;
        });

        await next(context);
    }
}