using Freyr.Shared.Kernel.Errors.Abstractions.Interfaces;
using Freyr.Shared.Kernel.Errors.Catcher;
using Freyr.Shared.Kernel.Errors.Catcher.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Freyr.Api.Extensions;

public static class DiExtension
{
    extension(IServiceCollection services)
    {
        public void ConfigureServices()
        {
            services.AddScoped<IErrorCatcher, ErrorCatcher>();
        }
    }
}