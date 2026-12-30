using System.Diagnostics;

namespace WebApi.Middleware;

public class LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var watch = Stopwatch.StartNew();

        await next(context);

        logger.LogInformation("{Method} {Path} => {Status} ({Time} ms)",
            context.Request.Method, context.Request.Path,
            context.Response.StatusCode, watch.ElapsedMilliseconds);
    }
}
