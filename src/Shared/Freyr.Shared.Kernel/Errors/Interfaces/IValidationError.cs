namespace Freyr.Shared.Kernel.Errors.Interfaces;

public interface IValidationError : IHttpError
{
    HttpError[]? Errors { get; set; }
}