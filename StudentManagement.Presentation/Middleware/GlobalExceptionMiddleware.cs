using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace StudentSkillManagement.Presentation.Middleware
{
    public sealed class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;
        private readonly IHostEnvironment _environment;

        public GlobalExceptionMiddleware(
            RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger,
            IHostEnvironment environment)
        {
            _next = next;
            _logger = logger;
            _environment = environment;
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
            if (exception is OperationCanceledException && context.RequestAborted.IsCancellationRequested)
            {
                _logger.LogInformation("Request {Method} {Path} was cancelled by the client.",
                    context.Request.Method,
                    context.Request.Path);

                if (!context.Response.HasStarted)
                {
                    context.Response.StatusCode = 499;
                }

                return;
            }

            if (context.Response.HasStarted)
            {
                _logger.LogWarning(
                    exception,
                    "Response has already started; skipping exception payload for {Method} {Path}.",
                    context.Request.Method,
                    context.Request.Path);
                return;
            }

            if (exception is ValidationException validationException)
            {
                await WriteValidationProblemAsync(context, validationException);
                return;
            }

            var (statusCode, title, type, detail, logLevel) = MapException(exception);

            _logger.Log(
                logLevel,
                exception,
                "Request {Method} {Path} failed with {StatusCode}: {Message}",
                context.Request.Method,
                context.Request.Path,
                statusCode,
                exception.Message);

            var problemDetails = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Type = type,
                Detail = detail,
                Instance = context.Request.Path
            };
            problemDetails.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: context.RequestAborted);
        }

        private async Task WriteValidationProblemAsync(
            HttpContext context,
            ValidationException validationException)
        {
            _logger.LogWarning(
                validationException,
                "Request validation failed for {Method} {Path}.",
                context.Request.Method,
                context.Request.Path);

            var errors = validationException.Errors
                .GroupBy(error => error.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(error => error.ErrorMessage).Distinct().ToArray());

            var problemDetails = new ValidationProblemDetails(errors)
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "One or more validation errors occurred.",
                Type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                Instance = context.Request.Path
            };
            problemDetails.Extensions["traceId"] = context.TraceIdentifier;

            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsJsonAsync(
                problemDetails,
                options: null,
                contentType: "application/problem+json",
                cancellationToken: context.RequestAborted);
        }

        private (int StatusCode, string Title, string Type, string? Detail, LogLevel Level) MapException(
            Exception exception) => exception switch
        {
            BadHttpRequestException badRequestEx => (
                badRequestEx.StatusCode,
                "Bad request.",
                "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                badRequestEx.Message,
                LogLevel.Warning),

            ArgumentException argumentEx => (
                StatusCodes.Status400BadRequest,
                "Invalid request.",
                "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                argumentEx.Message,
                LogLevel.Warning),

            KeyNotFoundException notFoundEx => (
                StatusCodes.Status404NotFound,
                "Resource not found.",
                "https://tools.ietf.org/html/rfc9110#section-15.5.5",
                notFoundEx.Message,
                LogLevel.Warning),

            UnauthorizedAccessException unauthorizedEx => (
                StatusCodes.Status401Unauthorized,
                "Unauthorized.",
                "https://tools.ietf.org/html/rfc9110#section-15.5.2",
                unauthorizedEx.Message,
                LogLevel.Warning),

            InvalidOperationException conflictEx => (
                StatusCodes.Status409Conflict,
                "Operation conflict.",
                "https://tools.ietf.org/html/rfc9110#section-15.5.10",
                conflictEx.Message,
                LogLevel.Warning),

            NotImplementedException notImplementedEx => (
                StatusCodes.Status501NotImplemented,
                "Not implemented.",
                "https://tools.ietf.org/html/rfc9110#section-15.6.2",
                _environment.IsDevelopment() ? notImplementedEx.Message : null,
                LogLevel.Error),

            _ => (
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.",
                "https://tools.ietf.org/html/rfc9110#section-15.6.1",
                _environment.IsDevelopment() ? exception.Message : null,
                LogLevel.Error)
        };
    }
}
