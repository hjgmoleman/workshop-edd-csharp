using Workshop.Edd.Server.Api;
using Workshop.Edd.Server.Services;

namespace Workshop.Edd.Server.Initialization;

public static class Init
{
    public static async Task InitializeJokes(QuoteService service, CancellationToken cancellationToken)
    {
        await service.InitializeAsync(cancellationToken);
    }
}