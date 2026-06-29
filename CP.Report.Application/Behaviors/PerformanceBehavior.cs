using CP.Report.Application.Abstractions.Attributes;
using CP.Report.Domain.Shared.General;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;

namespace CP.Report.Application.Behaviors
{
    public class PerformanceBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    {
        private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly int _slowThresholdMs = 1000;
        public PerformanceBehavior(
            ILogger<PerformanceBehavior<TRequest, TResponse>> logger
            , IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }
        private string GetTraceId()
        {
            return _httpContextAccessor.HttpContext?.TraceIdentifier
                   ?? System.Diagnostics.Activity.Current?.Id
                   ?? "no-trace";
        }
        private string GetHandler()
        {
            return RequestContext.CurrentHandler.Value ?? "unknown-handler";
        }
        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            var traceId = GetTraceId();

            using (_logger.BeginScope(new Dictionary<string, object>
            {
                ["TraceId"] = traceId
            }))
            {
                var sw = Stopwatch.StartNew();

                var response = await next();
                var handler = GetHandler();
                sw.Stop();


                if (sw.ElapsedMilliseconds > _slowThresholdMs)
                {
                    var requestType = typeof(TRequest);
                    var shouldLogBody =
               Attribute.IsDefined(requestType, typeof(LogRequestAttribute));
                    var body = string.Empty;
                    if (shouldLogBody)
                    {
                        body = JsonSerializer.Serialize(request);
                    }
                    _logger.LogWarning(
                    "TraceId : {traceId} | Handler: {Handler}\n Long Running Request: {Request} ({Elapsed} ms)  Body: {Body}"
                     , traceId
                     , handler,
                    typeof(TRequest).Name,
                    sw.ElapsedMilliseconds, body);
                }
                else
                {
                    _logger.LogInformation(
                    "TraceId : {traceId} | Handler: {Handler}\n  {Request} executed in {Elapsed} ms"
                     , traceId
                     , handler,
                    typeof(TRequest).Name,
                    sw.ElapsedMilliseconds);
                }
                RequestContext.CurrentHandler.Value = null;
                return response;
            }
        }
    }
}
