using Freyr.Shared.Kernel.Errors.Abstractions;

namespace Freyr.Shared.Kernel.Errors.Catcher.Interfaces;

public interface IErrorCatcher
{
    public IEnumerable<Error> Catch(Exception exception);
}