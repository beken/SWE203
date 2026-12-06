using System.Diagnostics;

namespace CineClub.Middleware;

// Logs every request: method, path, status code and how long it took
public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;                        // the next middleware in the pipeline
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();                      // before: the request is on its way in

        await _next(context);                                      // the rest of the pipeline runs here

        stopwatch.Stop();                                          // after: the response is on its way out

        // static files (.css, .js, .ico ...) at Debug level: hidden with the default log settings
        bool isStaticFile = Path.HasExtension(context.Request.Path.Value);
        var level = isStaticFile ? LogLevel.Debug : LogLevel.Information;

        _logger.Log(level, "{Method} {Path} -> {StatusCode} in {Elapsed} ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds);
    }
}
