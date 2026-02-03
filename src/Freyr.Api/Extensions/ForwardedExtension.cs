using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Extensions.DependencyInjection;

namespace Freyr.Api.Extensions;

public static class ForwardedExtension
{
    extension(WebApplicationBuilder builder)
    {
        public void ConfigureForwardedHeaders()
        {
            builder.Services.Configure<ForwardedHeadersOptions>(options =>
            {
                options.ForwardedHeaders =
                    ForwardedHeaders.XForwardedFor |
                    ForwardedHeaders.XForwardedProto |
                    ForwardedHeaders.XForwardedHost;

                //infra controlada
                options.KnownIPNetworks.Clear();
                options.KnownProxies.Clear();
            });
        }
    }
}