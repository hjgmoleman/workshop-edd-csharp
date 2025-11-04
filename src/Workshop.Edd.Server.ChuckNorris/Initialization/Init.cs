using Workshop.Edd.Server.ChuckNorris.Api;
using Workshop.Edd.Server.ChuckNorris.Services;

namespace Workshop.Edd.Server.ChuckNorris.Initialization;

public static class Init
{
    public static async Task InitializeJokes(QuoteService service, CancellationToken cancellationToken)
    {
        await service.InitializeAsync(cancellationToken);
    }
}