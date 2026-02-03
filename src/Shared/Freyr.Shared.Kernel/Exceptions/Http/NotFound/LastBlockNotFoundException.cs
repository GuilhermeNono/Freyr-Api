using Freyr.Shared.Kernel.Exceptions.Http.NotFound.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.NotFound;

public class LastBlockNotFoundException() : NotFoundException(ErrorMessage.Exception.LastBlockNotFound())
{
    
}