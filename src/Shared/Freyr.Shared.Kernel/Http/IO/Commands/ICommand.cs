using MediatR;

namespace Freyr.Shared.Kernel.Http.IO.Commands;

public interface ICommand<out T> : IRequest<T>
{
}

public interface ICommand : IRequest
{
}
