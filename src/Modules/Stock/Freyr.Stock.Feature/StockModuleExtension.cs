using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Freyr.Stock.Feature;

public static class StockModuleExtension
{
    public static void AddStockModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(StockModuleExtension).Assembly));
    }

    public static void MapStockEndpoints(this IEndpointRouteBuilder app)
    {
    }

}
