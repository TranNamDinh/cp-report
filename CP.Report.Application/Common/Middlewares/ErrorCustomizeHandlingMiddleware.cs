using CP.Report.Domain.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Application.Common.Middlewares;

public class ErrorCustomizeHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorCustomizeHandlingMiddleware> _logger;

    public ErrorCustomizeHandlingMiddleware(RequestDelegate next, ILogger<ErrorCustomizeHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (HttpResponseCustomizeException ex)
        {
            _logger.LogError(ex, "Custom exception caught");
            context.Response.StatusCode = ex.StatusCode;
            context.Response.ContentType = "application/json";

            var response = JsonConvert.SerializeObject(ex.Value);
            await context.Response.WriteAsync(response);
        }
    }
}
