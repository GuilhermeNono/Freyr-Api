using Freyr.Shared.Kernel.Exceptions.Http.Unauthorized.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.Unauthorized;

public class LoginNotFoundException : UnauthorizedException
{
    public LoginNotFoundException() : base(ErrorMessage.Exception.LoginNotFound())
    {
    }
}