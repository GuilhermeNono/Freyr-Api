using Microsoft.AspNetCore.Builder;
using Serilog;

namespace Freyr.Api.Extensions;

public static class SerilogExtension
{
    extension(WebApplicationBuilder builder)
    {
        public void ConfigureSerilog()
        {
            builder.Host.UseSerilog((context, configuration) =>
            {
                configuration.ReadFrom.Configuration(context.Configuration);
            });
        }
    }
}