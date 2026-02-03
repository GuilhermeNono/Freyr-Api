using Freyr.Shared.Kernel.Configuration;

namespace Freyr.Api.Configurations;

public class MediatRConfiguration : IMediatRConfiguration
{
    public string Key { get; set; } = string.Empty;
}