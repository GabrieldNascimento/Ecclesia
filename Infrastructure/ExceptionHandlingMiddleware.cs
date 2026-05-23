using Ecclesia.Application.Common.Exceptions;
namespace Ecclesia.Infrastructure
{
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
                _logger.LogError(exception,
                    "An unhandled exception occurred: {Message}",
                    exception.Message);

                await HandleExceptionAsync(context, exception);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
        context.Response.ContentType = "application/json";

        var traceId = context.TraceIdentifier;

        int statusCode;
        string errorMessage;

        if (exception is AppException appException)
        {
            statusCode = appException.StatusCode;
            errorMessage = appException.Message;
        }
        else
        {
            // ✔ fallback .NET
            (statusCode, errorMessage) = exception switch
            {
                ArgumentNullException ex =>
                    (400, $"A required parameter is missing: {ex.ParamName}"),

                ArgumentException ex =>
                    (400, ex.Message),

                KeyNotFoundException ex =>
                    (404, ex.Message),

                InvalidOperationException ex =>
                    (400, ex.Message),

                _ =>
                    (500, "An internal server error occurred. Please try again later.")
            };
        }

        var errorResponse = new
        {
            success = false,
            message = errorMessage,
            error = new
            {
                statusCode,
                message = errorMessage,
                traceId
            }
        };

        context.Response.StatusCode = statusCode;

        return context.Response.WriteAsJsonAsync(errorResponse);
        }
    }
    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandling(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}