namespace GBC_Travel_Group_48.Middleware;

// Logs the path and response status code of every request
public class RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var method = context.Request.Method;
        var path = context.Request.Path.Value;
        await next(context);
        logger.LogInformation("{Method} {Path} responded {StatusCode}", method, path, context.Response.StatusCode);
    }
}
