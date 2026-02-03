using Freyr.Api.Configurations;
using Freyr.Shared.Kernel.Configuration;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Freyr.Api.Extensions;

public static class ConfigurationExtension
{
    extension(IServiceCollection services)
    {
        private void AddConfiguration<TService, TIService>(IConfiguration configuration)
            where TService : class where TIService : class
        {
            services.Configure<TService>(configuration.GetSection(nameof(TService)));
            services.AddSingleton(GetConfiguration<TService, TIService>(configuration));
        }

        public void RegisterConfiguration(IConfiguration configuration)
        {
            services.AddConfiguration<JwtConfiguration, IJwtConfiguration>(configuration);
            services.AddConfiguration<CryptographyConfiguration, ICryptographyConfiguration>(configuration);
            services.AddConfiguration<MediatRConfiguration, IMediatRConfiguration>(configuration);
        }
    }

    public static TIService GetConfiguration<TService, TIService>(IConfiguration configuration)
    {
        var instance = (TIService)Activator.CreateInstance(typeof(TService))!;
        configuration.GetSection(instance.GetType().Name).Bind(instance);

        return instance;
    }
}