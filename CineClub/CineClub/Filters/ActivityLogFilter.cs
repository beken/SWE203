using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CineClub.Filters;

// Action filter: runs around every controller action (registered globally in Program.cs).
// Unlike middleware, it knows MVC details: which controller and action were chosen.
public class ActivityLogFilter : IAsyncActionFilter
{
    private readonly ILogger<ActivityLogFilter> _logger;

    public ActivityLogFilter(ILogger<ActivityLogFilter> logger)
    {
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        // before the action: model binding is done, the action has not run yet
        var user = context.HttpContext.User.Identity?.Name ?? "anonymous";
        var controller = context.RouteData.Values["controller"];
        var action = context.RouteData.Values["action"];

        var stopwatch = Stopwatch.StartNew();
        var executed = await next();            // run the action
        stopwatch.Stop();

        // after the action: we know if it threw an exception
        if (executed.Exception != null && !executed.ExceptionHandled)
            _logger.LogWarning("{User} ran {Controller}.{Action} and it failed after {Elapsed} ms",
                user, controller, action, stopwatch.ElapsedMilliseconds);
        else
            _logger.LogInformation("{User} ran {Controller}.{Action} in {Elapsed} ms",
                user, controller, action, stopwatch.ElapsedMilliseconds);
    }
}
