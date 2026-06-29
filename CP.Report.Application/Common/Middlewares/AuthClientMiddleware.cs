using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;


namespace CP.Report.Application.Common.Middlewares;

public class AuthClientMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public AuthClientMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    public async Task Invoke(HttpContext context)
    {

        if (context.Request.Path.StartsWithSegments("/connect") ||
          context.Request.Path.StartsWithSegments("/identity"))
        {
            if (!context.Request.Headers.TryGetValue("X-Internal-Key", out var key)
                || key != _configuration["Auth:InternalKey"])
            {
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("Forbidden");
                return;
            }
        }

        await _next(context);
    }

}
