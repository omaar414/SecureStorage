using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SecureStorage.Api.Middleware
{
    public sealed class ErrorHandlingMiddleware
    {
        private readonly ILogger<ErrorHandlingMiddleware> _logger;
        private RequestDelegate _next;
        public ErrorHandlingMiddleware(ILogger<ErrorHandlingMiddleware> logger, RequestDelegate next)
        {
            _logger = logger;
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,$"Unhandled exception while processing {context.Request.Path}");
                await WriteProblemDetailAsync(context, ex);
            }
        }
        private static async Task WriteProblemDetailAsync(HttpContext context, Exception ex)
        {
            var (status, title) = MapException(ex);
            context.Response.Clear();
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/problem+json";

            var problem = new
            {
                type = $"https://httpstatuses.com/{status}",
                title,
                status,
                detail = appSafeDetail(ex),
                traceId = context.TraceIdentifier
            };

            await context.Response.WriteAsJsonAsync(problem);

            static (int status, string title) MapException(Exception e) =>
            e switch
            {
                ArgumentNullException => (StatusCodes.Status400BadRequest, "Missing or null argument."),
                ArgumentException => (StatusCodes.Status400BadRequest, "Invalid argument."),
                NotSupportedException => (StatusCodes.Status415UnsupportedMediaType, "Unsupported media type or operation."),
                FileNotFoundException => (StatusCodes.Status404NotFound, "Resource not found."),
                KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource not found."),
                UnauthorizedAccessException => (StatusCodes.Status403Forbidden, "Forbidden."),
                OperationCanceledException => (499, "Client closed request."), // no estándar, pero útil
                InvalidOperationException => (StatusCodes.Status409Conflict, "Invalid operation."),
                IOException => (StatusCodes.Status500InternalServerError, "I/O error occur while processing the request."),
                TimeoutException => (StatusCodes.Status504GatewayTimeout, "The operation Timed Out"),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error has occurred")
            };
            static string? appSafeDetail(Exception e)
            {
                return e is ArgumentException or ArgumentNullException ? e.Message : null;
            }
        }


    }
}