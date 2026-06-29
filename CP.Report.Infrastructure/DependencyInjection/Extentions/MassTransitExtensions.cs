using System.Reflection;
using Casper.Library.RabbitMq;
using Casper.Library.RabbitMq.Masstransit.Abstractions;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CP.Report.Infrastructure.DependencyInjection.Extentions;

public static class ConsumerRegistrationExtensions
{


    public static void AddConsumersWithQueue(this IBusRegistrationConfigurator cfg, Assembly assembly)
    {
        var consumerTypes = assembly.GetTypes()
            .Where(t => typeof(IConsumer).IsAssignableFrom(t) && !t.IsAbstract && t.IsClass);

        foreach (var consumerType in consumerTypes)
            cfg.AddConsumer(consumerType);
    }

    public static void ConfigureEndpointsWithQueue(
        this IRabbitMqBusFactoryConfigurator cfg,
        IBusRegistrationContext context,
        Assembly assembly)
    {

        var consumerTypes = assembly.GetTypes()
            .Where(t => typeof(IConsumer).IsAssignableFrom(t) && !t.IsAbstract && t.IsClass);

        var queueNames = consumerTypes
    .Select(t => t.GetCustomAttribute<QueueBindingAttribute>()?.QueueName)
    .Where(q => !string.IsNullOrWhiteSpace(q))
    .Distinct()
    .ToList();
        foreach (var queueName in queueNames)
        {
            var consumersForQueue = consumerTypes
                .Where(t => t.GetCustomAttribute<QueueBindingAttribute>()?.QueueName == queueName);

            cfg.ReceiveEndpoint(queueName, e =>
            {
                e.ConfigureConsumeTopology = false;
                e.Durable = false;
                e.Exclusive = false;
                e.AutoDelete = false;
                e.PublishFaults = false;
                foreach (var consumerType in consumersForQueue)
                {
                    var bindingAttr = consumerType.GetCustomAttribute<QueueBindingAttribute>();

                    e.ConfigureConsumer(context, consumerType);
                    e.Bind($"{bindingAttr.ExchangeName}", x =>
                    {

                        x.ExchangeType = bindingAttr.ExchangeType;

                        if (!string.IsNullOrWhiteSpace(bindingAttr.RoutingKey))
                            x.RoutingKey = bindingAttr.RoutingKey;
                    });
                }

            });
        }
        var applicationAssembly = typeof(IPublishMessage).Assembly;
        var publishTypes = applicationAssembly.GetTypes()
            .Where(t => typeof(IPublishMessage).IsAssignableFrom(t) && !t.IsAbstract && t.IsClass);

        foreach (var msgType in publishTypes)
        {
            var bindingAttr = msgType.GetCustomAttribute<QueueBindingAttribute>();
            if (bindingAttr == null) continue;

            if (msgType == null) continue;


            cfg.Publish(msgType, x =>
            {
                x.ExchangeType = bindingAttr.ExchangeType;
            });

        }
    }
}
public static class MassTransitExtensions
{
    public static IServiceCollection AddRabbitMqMessaging(
        this IServiceCollection services, IConfiguration configuration)
    {


        services.AddMassTransit(x =>
        {
            x.AddConsumersWithQueue(typeof(MassTransitExtensions).Assembly);

            x.UsingRabbitMq((context, cfg) =>
            {
                var rabbitSettings = configuration
    .GetSection("RabbitMQ")
    .Get<RabbitMqSettings>();
                string vhost = rabbitSettings.VirtualHost;

                //var uri = vhost == "/"
                //    ? new Uri($"rabbitmq://{rabbitSettings.HostName}:{rabbitSettings.Port}/")
                //    : new Uri($"rabbitmq://{rabbitSettings.HostName}:{rabbitSettings.Port}{vhost}");
                var uri = new Uri($"rabbitmq://{rabbitSettings.HostName}:{rabbitSettings.Port}/{rabbitSettings.VirtualHost}");

                cfg.Host(uri, h =>
                {
                    h.Username(rabbitSettings.UserName);
                    h.Password(rabbitSettings.Password);
                });
                cfg.ConfigureEndpointsWithQueue(context, typeof(MassTransitExtensions).Assembly);
                cfg.UseRawJsonSerializer(RawSerializerOptions.All, isDefault: true);
                cfg.UseRawJsonDeserializer(RawSerializerOptions.All, isDefault: true);
            });
        });
        return services;
    }
}

