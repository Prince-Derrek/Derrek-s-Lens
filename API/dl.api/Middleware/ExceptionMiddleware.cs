using Serilog;
using System.Net;
using System.Text.Json;

namespace dl.api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await _next(httpContext);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(httpContext, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            Log.Error(exception, "An unhandled exception occurred during API request processing: {ErrorMessage}", exception.Message);

            var response = new
            {
                TraceId = context.TraceIdentifier,
                Status = context.Response.StatusCode,
                Message = "An unexpected error occurred. Please try again later.",
                Detail = exception.Message 
            };

            return context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
