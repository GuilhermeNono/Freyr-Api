using Freyr.Shared.Kernel.Exceptions.Http.Unauthorized.Abstractions;
using Freyr.Shared.Kernel.Messages;

namespace Freyr.Shared.Kernel.Exceptions.Http.Unauthorized;

public class ExpiredTokenException() : UnauthorizedException(ErrorMessage.Exception.ExpiredTokenException())
{
    
}