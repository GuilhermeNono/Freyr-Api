using Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.UnprocessableEntity.Permissions;

public class PermissionRoleNotFoundException(string role) : UnprocessableEntityException(ErrorMessage.Exception.PermissionRoleNotFound(role))
{
    
}
