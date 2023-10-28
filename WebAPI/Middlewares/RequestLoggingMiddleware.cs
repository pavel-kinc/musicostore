namespace WebAPI.Middlewares;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        _logger.LogInformation("=====================================================================");
        _logger.LogInformation($"Received request: {context.Request.Method} {context.Request.Path}");
        _logger.LogInformation("=====================================================================");

        await _next(context);
    }
}