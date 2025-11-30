using Serilog.Context;
using VendorRisk.Api.Common;

namespace VendorRisk.Api.Middleware;

public sealed class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task Invoke(HttpContext context)
    {
        string correlationId = context.Request.Headers.TryGetValue(ApiConstants.CorrelationIdHeader, out var existing)
            && !string.IsNullOrWhiteSpace(existing)
            ? existing.ToString()
            : Guid.NewGuid().ToString();

        context.Response.OnStarting(() =>
        {
            if (!context.Response.Headers.ContainsKey(ApiConstants.CorrelationIdHeader))
            {
                context.Response.Headers.Append(ApiConstants.CorrelationIdHeader, correlationId);
            }
            return Task.CompletedTask;
        });

        using (LogContext.PushProperty("CorrelationId", correlationId))
        {
            context.TraceIdentifier = correlationId;
            await _next(context);
        }
    }
}
