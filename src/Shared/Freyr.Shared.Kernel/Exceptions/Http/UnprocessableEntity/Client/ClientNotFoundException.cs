using Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Client;

public class ClientNotFoundException() : UnprocessableEntityException(ErrorMessage.Exception.ClientNotFound())
{
    
}