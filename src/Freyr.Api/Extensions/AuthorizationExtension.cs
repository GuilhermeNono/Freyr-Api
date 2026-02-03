using System.Text;
using Freyr.Shared.Kernel.Configuration;
using Freyr.Shared.Kernel.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Freyr.Api.Extensions;

public static class AuthorizationExtension
{
    #region || Auth ||

    public static IServiceCollection ConfigureAuthentication(this IServiceCollection services)
    {
        var jwtConfiguration = services.BuildServiceProvider().GetRequiredService<IJwtConfiguration>();

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.Authority = "https://localhost:7178";
                options.Audience = jwtConfiguration.Audience;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtConfiguration.Issuer,
                    ValidAudience = jwtConfiguration.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtConfiguration.SecretKey)),
                    ClockSkew = TimeSpan.Zero
                };
            });

        return services;
    }

    public static void ConfigureAuthorization
        (this IServiceCollection services)
    {
        services.AddAuthorizationBuilder()
            .AddPolicy(RoleHelper.Administrator, policy => { policy.RequireRole(RoleHelper.Administrator); })
            .AddPolicy(RoleHelper.User, policy => { policy.RequireRole(RoleHelper.User); });
    }

    #endregion
}