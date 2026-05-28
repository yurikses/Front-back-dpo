using CampusHub.ConfigCenter.Models;
using Microsoft.Extensions.Options;

namespace CampusHub.ConfigCenter.Middleware;

public sealed class PortalHeaderMiddleware
{
    private readonly RequestDelegate _next;
    private readonly PortalOptions _portalOptions;

    public PortalHeaderMiddleware(RequestDelegate next, IOptions<PortalOptions> portalOptions)
    {
        _next = next;
        _portalOptions = portalOptions.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            context.Response.Headers["X-Portal-Title"] = _portalOptions.Title;
            context.Response.Headers["X-Portal-Semester"] = _portalOptions.Semester;
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
