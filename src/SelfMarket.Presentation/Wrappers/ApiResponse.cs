using System.Net;

namespace SelfMarket.Presentation.Wrappers;

internal class ApiResponse {
    public bool Success { get; init; }
    public string Message { get; init; } = string.Empty;
    public HttpStatusCode StatusCode { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public List<string>? Errors { get; init; }
    public Guid? TraceId { get; init; }
    public string? Path { get; init; }

    public static ApiResponse Ok(string message = "Operation successful.") => new() {
        Success = true,
        Message = message,
        StatusCode = HttpStatusCode.OK
    };

    public static ApiResponse Fail(string message, HttpStatusCode statusCode, Guid traceId, string path,
        List<string>? errors = null) =>
        new() {
            Success = false,
            Message = message,
            StatusCode = statusCode,
            Errors = errors,
            TraceId = traceId,
            Path = path
        };

    public static ApiResponse ValidationFail(List<string> errors, Guid traceId, string path,
        string message = "Validation failed.") =>
        new() {
            Success = false,
            Message = message,
            StatusCode = HttpStatusCode.UnprocessableContent,
            Errors = errors,
            TraceId = traceId,
            Path = path
        };

    public static ApiResponse NotFound(Guid traceId, string path, string message = "Record not found.") =>
        new() {
            Success = false,
            Message = message,
            StatusCode = HttpStatusCode.NotFound,
            TraceId = traceId,
            Path = path
        };

    public static ApiResponse Unauthorized(Guid traceId, string path,
        string message = "You are not authorized to perform this action.") =>
        new() {
            Success = false,
            Message = message,
            StatusCode = HttpStatusCode.Unauthorized,
            TraceId = traceId,
            Path = path
        };
}

internal sealed class ApiResponse<TData> : ApiResponse {
    public TData? Data { get; init; }

    public static ApiResponse<TData> Ok(TData data, string message = "Operation successful.") =>
        new() {
            Success = true,
            Message = message,
            Data = data,
            StatusCode = HttpStatusCode.OK
        };

    public static ApiResponse<TData> Created(TData data, string message = "Record created successfully.") =>
        new() {
            Success = true,
            Message = message,
            Data = data,
            StatusCode = HttpStatusCode.Created
        };

    public new static ApiResponse<TData> Fail(string message, HttpStatusCode statusCode, Guid traceId, string path,
        List<string>? errors = null) =>
        new() {
            Success = false,
            Message = message,
            StatusCode = statusCode,
            Errors = errors,
            TraceId = traceId,
            Path = path
        };

    public new static ApiResponse<TData> ValidationFail(List<string> errors, Guid traceId, string path,
        string message = "Validation failed.") =>
        new() {
            Success = false,
            Message = message,
            StatusCode = HttpStatusCode.UnprocessableContent,
            Errors = errors,
            TraceId = traceId,
            Path = path
        };

    public new static ApiResponse<TData> NotFound(Guid traceId, string path, string message = "Record not found.") =>
        new() {
            Success = false,
            Message = message,
            StatusCode = HttpStatusCode.NotFound,
            TraceId = traceId,
            Path = path
        };

    public new static ApiResponse<TData> Unauthorized(Guid traceId, string path,
        string message = "You are not authorized to perform this action.") =>
        new() {
            Success = false,
            Message = message,
            StatusCode = HttpStatusCode.Unauthorized,
            TraceId = traceId,
            Path = path
        };
}