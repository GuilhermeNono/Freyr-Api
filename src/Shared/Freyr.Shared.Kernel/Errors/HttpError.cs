using Freyr.Shared.Kernel.Errors.Abstractions;

namespace Freyr.Shared.Kernel.Errors;

public class HttpError : Error
{
    public HttpError(string? code, string? description) : base(code, description)
    {
    }

    public HttpError()
    {
    }
}