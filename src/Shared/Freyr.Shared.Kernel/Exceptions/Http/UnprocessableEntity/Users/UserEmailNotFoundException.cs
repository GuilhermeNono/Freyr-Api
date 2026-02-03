using Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Users;

public class UserEmailNotFoundException() : UnprocessableEntityException(ErrorMessage.Exception.UserEmailNotFound())
{
    
}
