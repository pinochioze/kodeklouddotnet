using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace KodeKloudApp.Middleware;

public class AccessLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AccessLoggingMiddleware> _logger;

    public AccessLoggingMiddleware(RequestDelegate next, ILogger<AccessLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();

            var request = context.Request;
            var response = context.Response;

            var logMessage = new
            {
                Timestamp = DateTime.UtcNow,
                Method = request.Method,
                Path = request.Path.Value,
                QueryString = request.QueryString.Value,
                StatusCode = response.StatusCode,
                ContentType = response.ContentType,
                ElapsedMilliseconds = stopwatch.ElapsedMilliseconds,
                RemoteIP = context.Connection.RemoteIpAddress?.ToString(),
                UserAgent = request.Headers["User-Agent"].ToString()
            };

            if (response.StatusCode >= 400)
            {
                _logger.LogWarning("HTTP Request: {@AccessLog}", logMessage);
            }
            else
            {
                _logger.LogInformation("HTTP Request: {@AccessLog}", logMessage);
            }
        }
    }
}
