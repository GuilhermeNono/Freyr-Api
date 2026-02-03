using MediatR;

namespace Freyr.Shared.Kernel.Http.IO.Queries;

public interface IQueryHandler<in TRequest, TResponse> : IRequestHandler<TRequest, TResponse> where TRequest : IQuery<TResponse>
{
}

public interface IQueryHandler<in TRequest> : IRequestHandler<TRequest> where TRequest : IQuery
{
}
