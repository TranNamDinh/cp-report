
using CP.Report.Job.BackgroundJobs.BackgroundJobQueues;
using CP.Report.Job.BackgroundJobs.BackgroundWorkers;

namespace CP.Report.Presentation.Job
{
    public static class RegisterJobExtention
    {
        public static IServiceCollection AddJobServices(this IServiceCollection services)
        {
            services.AddSingleton<IBackgroundJobQueue, BackgroundJobQueue>();
            services.AddHostedService<BackgroundJobWorker>();
            // Register your jobs here

            return services;
        }
    }
}
