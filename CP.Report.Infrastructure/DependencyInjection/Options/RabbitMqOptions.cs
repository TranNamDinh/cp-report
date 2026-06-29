namespace CP.Report.Infrastructure.DependencyInjection.Options;
public class RabbitMqOptions
{
    public string RabbitMQConnection { get; set; }
    // ví dụ: "amqp://guest:guest@localhost:5672/"
    public bool? IsRabbitMqQueuePublisherEnabled { get; set; }
    public bool? IsRabbitMqQueueConsumerEnabled { get; set; }
    public string MessageQueue { get; set; }
    public int? MessageQueueNumberOfWorkers { get; set; }
    public int? MessageQueueMaxParallelism { get; set; }
}
