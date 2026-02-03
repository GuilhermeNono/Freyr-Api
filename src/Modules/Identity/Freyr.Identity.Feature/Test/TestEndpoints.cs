using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Freyr.Identity.Feature.Test;

public static class TestEndpoints
{
    private const string BaseRoute = "/api/v1/identities";
    private const string ControllerGroup = "Identities";

    public static IEndpointRouteBuilder MapControllers(this IEndpointRouteBuilder endpoints)
    {
        var group = endpoints
            .MapGroup(BaseRoute)
            .WithTags(ControllerGroup);

        group.MapGet("/",
            async (ISender sender, CancellationToken ct) =>
                TypedResults.Ok(await sender.Send(new GetTest.Command(), ct)));
        
        return endpoints;
    }
}