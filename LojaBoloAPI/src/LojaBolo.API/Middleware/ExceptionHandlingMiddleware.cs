using LojaBolo.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Text.Json;

namespace LojaBolo.API.Middleware;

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
            _logger.LogError(ex, "Unhandled exception occurred.");
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, title, details) = exception switch
        {
            NotFoundException ex => (HttpStatusCode.NotFound, "Resource Not Found", ex.Message),
            BusinessRuleException ex => (HttpStatusCode.UnprocessableEntity, "Business Rule Violation", ex.Message),
            Domain.Exceptions.ValidationException ex => (HttpStatusCode.BadRequest, "Validation Error", ex.Message),
            DomainException ex => (HttpStatusCode.BadRequest, "Domain Error", ex.Message),
            UnauthorizedAccessException ex => (HttpStatusCode.Unauthorized, "Unauthorized", ex.Message),
            InvalidOperationException ex => (HttpStatusCode.BadRequest, "Invalid Operation", ex.Message),
            _ => (HttpStatusCode.InternalServerError, "Internal Server Error", "An unexpected error occurred.")
        };

        context.Response.StatusCode = (int)statusCode;

        var problemDetails = new ProblemDetails
        {
            Status = (int)statusCode,
            Title = title,
            Detail = details,
            Instance = context.Request.Path
        };

        var json = JsonSerializer.Serialize(problemDetails, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
        await context.Response.WriteAsync(json);
    }
}
