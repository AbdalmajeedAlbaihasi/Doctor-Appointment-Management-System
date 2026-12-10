using System.Net;
using DoctorAppointment.Application.Common;
using FluentValidation;

namespace DoctorAppointment.API.Middlewares;

public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
        catch (ValidationException ex)
        {
            if (context.Response.HasStarted) throw;

            var errors = ex.Errors.Select(e => e.ErrorMessage).Distinct().ToList();
            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            await context.Response.WriteAsJsonAsync(
                ApiResponse<object>.Fail("Validation failed.", errors));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred: {Message}", ex.Message);

            if (context.Response.HasStarted) throw;

            var (statusCode, message) = ex switch
            {
                KeyNotFoundException => ((int)HttpStatusCode.NotFound, ex.Message),
                UnauthorizedAccessException => ((int)HttpStatusCode.Unauthorized, ex.Message),
                InvalidOperationException => ((int)HttpStatusCode.BadRequest, ex.Message),
                ArgumentException => ((int)HttpStatusCode.BadRequest, ex.Message),
                _ => ((int)HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again later.")
            };

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(ApiResponse<object>.Fail(message));
        }
    }
}
