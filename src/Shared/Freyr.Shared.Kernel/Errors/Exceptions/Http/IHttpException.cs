using System.Net;

namespace Freyr.Shared.Kernel.Errors.Exceptions.Http;

public interface IHttpException
{
    public HttpStatusCode StatusCode { get; }
    public string? Code { get; }
}