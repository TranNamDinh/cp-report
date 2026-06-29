using CP.Report.Job.BackgroundJobs.BackgroundJobQueues;
using CP.Report.Job.BackgroundJobs.BackgroundJobWrappers;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Job.BackgroundJobs.BackgroundWorkers
{
    public class BackgroundJobWorker : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IBackgroundJobQueue _queue;
        private readonly ILogger<BackgroundJobWorker> _logger;

        public BackgroundJobWorker(
            IServiceProvider serviceProvider,
            IBackgroundJobQueue queue,
            ILogger<BackgroundJobWorker> logger)
        {
            _serviceProvider = serviceProvider;
            _queue = queue;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("BackgroundJobWorker started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                if (_queue.TryDequeue(out var jobWrapper))
                {
                    await ProcessJobAsync(jobWrapper, stoppingToken);
                }
                else
                {
                    await Task.Delay(500, stoppingToken);
                }
            }
        }

        private async Task ProcessJobAsync(BackgroundJobWrapper wrapper, CancellationToken ct)
        {
            using var scope = _serviceProvider.CreateScope();

            var job = scope.ServiceProvider.GetRequiredService(wrapper.JobType);

            var method = wrapper.JobType
                .GetMethod("ExecuteAsync", BindingFlags.Public | BindingFlags.Instance);

            if (method == null)
            {
                _logger.LogError("Job type {JobType} does not contain ExecuteAsync method", wrapper.JobType.Name);
                return;
            }

            try
            {
                await (Task)method.Invoke(job, new[] { wrapper.Args, ct })!;
                _logger.LogInformation("Executed job {JobType}", wrapper.JobType.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error executing job {JobType}", wrapper.JobType.Name);
            }
        }
    }
}
