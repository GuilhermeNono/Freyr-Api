using Freyr.Shared.Kernel.Exceptions.Http.Conflict.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.Conflict;

public class UserAlreadyHasThatRoleException(string role) : ConflictException(ErrorMessage.Exception.UserAlreadyHasThatRole(role))
{
    
}
