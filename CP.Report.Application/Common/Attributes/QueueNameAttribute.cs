

namespace CP.Report.Application.Common.Attributes;


[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class QueueBindingAttribute : Attribute
{
    public string QueueName { get; }
    public string ExchangeName { get; }
    public string ExchangeType { get; }
    public string? RoutingKey { get; }

    public QueueBindingAttribute(string queueName,string exchangeName, string exchangeType ="direct", string? routingKey = null)
    {
        QueueName = queueName;
        ExchangeType = exchangeType;
        RoutingKey = routingKey;
        ExchangeName = exchangeName;
    }
}
