using System.ComponentModel;

namespace Freyr.Shared.Kernel.Enums;

public enum ApiRouteVersion
{
    None,
    [Description("v1")]
    Version1,
    [Description("v2")]
    Version2,
    [Description("v3")]
    Version3
}