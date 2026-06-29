using CP.Report.Job.BackgroundJobs.BackgroundJobQueues;
using Hangfire;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CP.Report.Job.DependencyInjections;

public static class HangfireExtensions
{
    public static IServiceCollection AddAppHangfire(this IServiceCollection services, IConfiguration config)
    {
        //services.AddTransient<IMyJob, MyJob>();   // ⬅⬅⬅ Thêm ở đây
        services.AddHangfire(hf =>
        {
            hf.UseSimpleAssemblyNameTypeSerializer()
              .UseRecommendedSerializerSettings()
              .UseSqlServerStorage(config.GetConnectionString("Job"));
        });

       

        return services;
    }

    public static IApplicationBuilder UseAppHangfireDashboard(this IApplicationBuilder app)
    {
        app.UseHangfireDashboard("/hangfire");
        return app;
    }
}
