using Freyr.Shared.Kernel.Http.IO.Commands;

namespace Freyr.Identity.Feature.Test;

public static class GetTest
{
    public record Command() : ICommand<Response>;
    
    public record Response(string Message);

    public class Handler : ICommandHandler<Command, Response>
    {
        public Task<Response> Handle(Command request, CancellationToken cancellationToken)
        {
            return Task.FromResult(new Response("Ola Mundo"));
        }
    }
}