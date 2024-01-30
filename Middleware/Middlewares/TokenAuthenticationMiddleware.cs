using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Middlewares;

public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenAuthenticationMiddleware> _logger;

    public TokenAuthenticationMiddleware(RequestDelegate next, ILogger<TokenAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        const string token = "123";
        var enteredToken = context.Request.Headers["Authorization"];

        if (enteredToken != token)
        {
            context.Response.StatusCode = 401;
            return;
        }

        await _next(context);
    }
}