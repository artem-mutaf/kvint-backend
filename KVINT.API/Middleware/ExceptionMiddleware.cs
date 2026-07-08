using System.Net;
using System.Text.Json;
using KVINT.Core.Exceptions;

namespace KVINT.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly IHostEnvironment _env;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
    {
        _next = next;
        _logger = logger;
        _env = env;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = ex switch
        {
            NotFoundException     => (HttpStatusCode.NotFound,           ex.Message),
            BadRequestException   => (HttpStatusCode.BadRequest,         ex.Message),
            UnauthorizedException => (HttpStatusCode.Unauthorized,       ex.Message),
            ForbiddenException    => (HttpStatusCode.Forbidden,          ex.Message),
            _                     => (HttpStatusCode.InternalServerError, "An unexpected error occurred")
        };

        context.Response.StatusCode = (int)statusCode;

        var response = new
        {
            statusCode = (int)statusCode,
            message,
            detail = _env.IsDevelopment() && ex is not NotFoundException
                         and not BadRequestException
                         and not UnauthorizedException
                         and not ForbiddenException
                ? ex.Message
                : null
        };

        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
