using Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity;

public class SignatureIsInvalidException() : UnprocessableEntityException(ErrorMessage.Exception.SignatureIsInvalid())
{
    
}