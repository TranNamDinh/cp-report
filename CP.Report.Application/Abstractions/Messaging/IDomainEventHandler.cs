using CP.Report.Domain.Primitives;
using MediatR;

namespace CP.Report.Application.Abstractions.Messaging;

public interface IDomainEventHandler<TEvent> : INotificationHandler<TEvent>
    where TEvent : IDomainEvent
{
}
