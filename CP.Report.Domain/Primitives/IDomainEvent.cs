using MediatR;

namespace CP.Report.Domain.Primitives;

public interface IDomainEvent : INotification
{
    public Guid Id { get; init; }
}
