using CP.Report.Domain.Shared;
using MediatR;

namespace CP.Report.Application.Abstractions.Messaging;

public interface ICommand : IRequest
{
}

public interface ICommand<TResponse> : IRequest<TResponse>
{
}
