using CP.Report.Domain.Shared.General;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using System.Data.Common;
using System.Diagnostics;

namespace CP.Report.Persistence.Interceptors;

public class CommandInterceptor : DbCommandInterceptor
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<CommandInterceptor> _logger;
    private readonly ConcurrentDictionary<Guid, Stopwatch> _timers = new();
    private readonly int _slowThresholdMs = 800; 
    public CommandInterceptor(IHttpContextAccessor httpContextAccessor
        , ILogger<CommandInterceptor> logger
        )
    {
        _logger = logger;
        _httpContextAccessor = httpContextAccessor;
    }
    private string GetHandler()
    {
        return RequestContext.CurrentHandler.Value ?? "unknown-handler";
    }
    private string GetTraceId()
    {
        return _httpContextAccessor.HttpContext?.TraceIdentifier
               ?? System.Diagnostics.Activity.Current?.Id
               ?? "no-trace";
    }

    private string AddTag(string sql)
    {
        var traceId = GetTraceId();
        var handler = GetHandler();
        return $"-- TraceId : {traceId} | Handler : {handler}\n{sql}";
    }
    private void LogIfSlow(DbCommand command, CommandExecutedEventData eventData)
    {
        var handler = GetHandler();
        if (handler != "unknown-handler")
        {
            if (_timers.TryRemove(eventData.CommandId, out var sw))
            {
                sw.Stop();

                if (sw.ElapsedMilliseconds > _slowThresholdMs)
                {
                    _logger.LogWarning(
                        " Slow SQL ({Elapsed} ms) | Handler: {Handler}\n{Sql}",
                        sw.ElapsedMilliseconds,
                        RequestContext.CurrentHandler.Value,
                        command.CommandText
                    );
                }
            }
        }
    }
    public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
    DbCommand command,
    CommandEventData eventData,
    InterceptionResult<DbDataReader> result,
    CancellationToken cancellationToken = default)
    {
        _timers[eventData.CommandId] = Stopwatch.StartNew();
        command.CommandText = AddTag(command.CommandText);

        return await base.ReaderExecutingAsync(command, eventData, result, cancellationToken);
    }
    public override async ValueTask<DbDataReader> ReaderExecutedAsync(
    DbCommand command,
    CommandExecutedEventData eventData,
    DbDataReader result,
    CancellationToken cancellationToken = default)
    {
        LogIfSlow(command, eventData);

        return await base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }
    public override async ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
    DbCommand command,
    CommandEventData eventData,
    InterceptionResult<int> result,
    CancellationToken cancellationToken = default)
    {
        _timers[eventData.CommandId] = Stopwatch.StartNew();

        command.CommandText = AddTag(command.CommandText);

        return await base.NonQueryExecutingAsync(command, eventData, result, cancellationToken);
    }
    public override async ValueTask<int> NonQueryExecutedAsync(
    DbCommand command,
    CommandExecutedEventData eventData,
    int result,
    CancellationToken cancellationToken = default)
    {
        LogIfSlow(command, eventData);
        return await base.NonQueryExecutedAsync(command, eventData, result, cancellationToken);
    }
    public override async ValueTask<InterceptionResult<object>> ScalarExecutingAsync(
    DbCommand command,
    CommandEventData eventData,
    InterceptionResult<object> result,
    CancellationToken cancellationToken = default)
    {
        _timers[eventData.CommandId] = Stopwatch.StartNew();

        command.CommandText = AddTag(command.CommandText);
        return await base.ScalarExecutingAsync(command, eventData, result, cancellationToken);
    }
    public override async ValueTask<object> ScalarExecutedAsync(
    DbCommand command,
    CommandExecutedEventData eventData,
    object result,
    CancellationToken cancellationToken = default)
    {
        LogIfSlow(command, eventData);
        return await base.ScalarExecutedAsync(command, eventData, result, cancellationToken);
    }
}
