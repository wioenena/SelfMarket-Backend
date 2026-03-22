using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;
using SelfMarket.Presentation.ExceptionHandlers;
using SelfMarket.Presentation.Middlewares;
using SelfMarket.Presentation.Wrappers;

namespace SelfMarket.Presentation;

internal static class DependencyInjection {
    extension(IServiceCollection services) {
        internal IServiceCollection AddPresentation() {
            // Core
            services.AddControllers().AddJsonOptions(options => {
                // Strict camelCase format
                options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.DictionaryKeyPolicy = JsonNamingPolicy.CamelCase;
                options.JsonSerializerOptions.PropertyNameCaseInsensitive = false;

                // Reject response
                options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
            });
            services.Configure<ApiBehaviorOptions>(options => {
                options.SuppressMapClientErrors = true;

                options.InvalidModelStateResponseFactory = actionContext => {
                    List<string> errors = actionContext.ModelState.Where(e => e.Value?.Errors.Count > 0)
                        .SelectMany(kvp => {
                            string propertyName = kvp.Key;
                            string camelCaseName = JsonNamingPolicy.CamelCase.ConvertName(propertyName);

                            return kvp.Value!.Errors.Select(e => string.IsNullOrEmpty(propertyName)
                                ? e.ErrorMessage
                                : e.ErrorMessage.Replace(propertyName, camelCaseName));
                        })
                        .ToList();

                    Guid traceId = actionContext.HttpContext.Items["TraceId"] is Guid id ? id : Guid.Empty;
                    string path = actionContext.HttpContext.Request.Path.Value ?? string.Empty;

                    ApiResponse response = ApiResponse.ValidationFail(errors, traceId, path,
                        "Invalid JSON payload format. Strict camelCase is required.");

                    return new UnprocessableEntityObjectResult(response);
                };
            });
            services.AddOpenApi();
            services.AddRouting(options => options.LowercaseUrls = true);

            // Middlewares
            services.AddScoped<TraceIdMiddleware>();
            services.AddScoped<StrictLowercaseMiddleware>();

            // Exception handling
            services.AddExceptionHandler<GlobalExceptionHandler>();
            services.AddProblemDetails();
            return services;
        }
    }

    extension(WebApplication app) {
        internal WebApplication UsePresentation() {
            // Exception handling
            app.UseExceptionHandler();

            // Middlewares
            app.UseMiddleware<TraceIdMiddleware>();
            app.UseMiddleware<StrictLowercaseMiddleware>();

            app.UseStatusCodePages(async statusCodeContext => {
                HttpContext httpContext = statusCodeContext.HttpContext;
                int statusCode = httpContext.Response.StatusCode;

                Guid traceId = httpContext.Items["TraceId"] is Guid id ? id : Guid.Empty;
                string path = httpContext.Request.Path.Value ?? string.Empty;

                string message = statusCode switch {
                    (int)HttpStatusCode.Unauthorized => "You are not authorized to perform this action.",
                    (int)HttpStatusCode.Forbidden => "You do not have permission to access this resource.",
                    (int)HttpStatusCode.NotFound => "The requested endpoint was not found.",
                    (int)HttpStatusCode.MethodNotAllowed => "The HTTP method is not allowed for this endpoint.",
                    (int)HttpStatusCode.UnsupportedMediaType =>
                        "Unsupported media type. Please ensure the 'Content-Type' header is set to 'application/json'.",
                    _ => $"An error occurred. Status code: {statusCode}"
                };

                ApiResponse response = ApiResponse.Fail(message, (HttpStatusCode)statusCode, traceId, path);

                httpContext.Response.ContentType = "application/json";
                await httpContext.Response.WriteAsJsonAsync(response);
            });

            // Core
            if (app.Environment.IsDevelopment()) {
                app.MapOpenApi();
                app.MapScalarApiReference();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.MapControllers();

            return app;
        }
    }
}