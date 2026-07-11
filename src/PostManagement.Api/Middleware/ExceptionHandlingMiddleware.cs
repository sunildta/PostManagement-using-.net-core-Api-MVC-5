using PostManagement.Application.Common.Exceptions;
using PostManagement.Application.DTOs.Common;
using System.Net;
using System.Text.Json;
using FluentValidation;

namespace PostManagement.API.Middleware;

/// <summary>
/// Catches every exception thrown anywhere in the pipeline and turns it into a consistent
/// ApiResponse&lt;object&gt; JSON body with the right HTTP status code. This keeps controllers
/// free of try/catch blocks - services just throw ApiException subclasses.
/// </summary>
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
        catch (Exception exception)
        {
            _logger.LogError(exception, "An unhandled exception occurred while processing the request.");
            await HandleExceptionAsync(context, exception);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        var (statusCode, message) = exception switch
        {
            ApiException apiException => (apiException.StatusCode, apiException.Message),
            ValidationException validationException => (
                (int)HttpStatusCode.BadRequest,
                string.Join(" | ", validationException.Errors.Select(e => e.ErrorMessage))),
            _ => ((int)HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again later.")
        };

        context.Response.StatusCode = statusCode;

        var response = ApiResponse<object>.FailureResponse(message);
        return context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }
}
