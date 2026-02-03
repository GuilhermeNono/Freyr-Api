using Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Authentication;

public class RefreshNotFoundException() : UnprocessableEntityException(ErrorMessage.Exception.RefreshNotFound())
{
    
}