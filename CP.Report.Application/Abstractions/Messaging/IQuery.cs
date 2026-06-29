using CP.Report.Domain.Shared;
using MediatR;

namespace CP.Report.Application.Abstractions.Messaging;

public interface IQuery<TResponse> : IRequest<TResponse>
{
}