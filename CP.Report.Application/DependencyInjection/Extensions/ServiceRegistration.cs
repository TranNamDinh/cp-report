using CP.Report.Application.Behaviors;
using CP.Report.Application.Services;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CP.Report.Application.DependencyInjection.Extensions;

public static class ServiceRegistration
{
    public static void AddServiceApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddTransient(typeof(IPipelineBehavior<,>),
    typeof(PerformanceBehavior<,>));
    }
}
