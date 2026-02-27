using System.Net;
using System.Text.Json;
using backend_user.Application.Exceptions;
using backend_user.Api.Responses;

namespace backend_user.Api.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, response) = exception switch
        {
            NotFoundException notFound => (HttpStatusCode.NotFound,
                new ErrorResponse(notFound.Message, "NOT_FOUND")),
            ConflictException conflict => (HttpStatusCode.Conflict,
                new ErrorResponse(conflict.Message, "CONFLICT")),
            ArgumentException arg => (HttpStatusCode.BadRequest,
                new ErrorResponse(arg.Message, "BAD_REQUEST")),
            _ => (HttpStatusCode.InternalServerError,
                new ErrorResponse("An unexpected error occurred.", "INTERNAL_ERROR"))
        };

        if ((int)statusCode >= 500)
            _logger.LogError(exception, "Unhandled exception");

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        }));
    }
}
