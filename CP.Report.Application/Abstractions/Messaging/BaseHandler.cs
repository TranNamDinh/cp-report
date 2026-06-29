using CP.Report.Application.Abstractions.Databases;
using CP.Report.Persistence.Data;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CP.Report.Application.Abstractions.Messaging;

public abstract class BaseHandler<TRequest, TResponse> : IRequestHandler<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    public BaseDbContext _contextRead { get; }
    public BaseDbContext _contextWrite { get; }

    protected BaseHandler(
        SysDbWriteContext contextWrite,
        SysDbReadContext contextRead
    )
    {
        _contextWrite = contextWrite;
        _contextRead = contextRead;
    }

    public abstract Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}

public abstract class BaseHandler<TRequest> : IRequestHandler<TRequest, Unit>
    where TRequest : IRequest<Unit>
{
    public BaseDbContext _contextRead { get; }
    public BaseDbContext _contextWrite { get; }

    protected BaseHandler(
        SysDbWriteContext contextWrite,
        SysDbReadContext contextRead
    )
    {
        _contextWrite = contextWrite;
        _contextRead = contextRead;
    }

    public abstract Task<Unit> Handle(TRequest request, CancellationToken cancellationToken);
}
