using MediatR;

namespace Freyr.Shared.Kernel.Http.IO.Queries;

public interface IQuery<out T> : IRequest<T>
{
}

public interface IQuery : IRequest
{
}
