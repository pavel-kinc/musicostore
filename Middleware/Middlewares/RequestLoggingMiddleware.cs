using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Middlewares;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    private readonly string _source;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger, string source = "API")
    {
        _next = next;
        _logger = logger;
        _source = source;
    }

    public async Task Invoke(HttpContext context)
    {
        _logger.LogInformation("[{Source}] Received request: {RequestMethod} {RequestPath}", _source, context.Request.Method, context.Request.Path);
        await _next(context);
    }
}