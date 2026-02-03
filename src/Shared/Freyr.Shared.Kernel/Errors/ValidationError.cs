using System.Text.Json.Serialization;
using Freyr.Shared.Kernel.Errors.Interfaces;

namespace Freyr.Shared.Kernel.Errors;

public class ValidationError : HttpError, IValidationError
{
    public ValidationError(string? code, string? description) : base(code, description)
    {
    }

    public ValidationError()
    {
    }

    [JsonPropertyOrder(4)]
    public HttpError[]? Errors { get; set; }
}