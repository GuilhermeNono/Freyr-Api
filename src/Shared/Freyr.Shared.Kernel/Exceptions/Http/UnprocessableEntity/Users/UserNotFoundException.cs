using Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Users;

public class UserNotFoundException : UnprocessableEntityException
{
    public UserNotFoundException(Guid id) : base(ErrorMessage.Exception.UserNotFound(id))
    {
    }
}