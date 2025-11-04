using NCronJob;
using Workshop.Edd.Models;

namespace Workshop.Edd.Server.ChuckNorris.Services;

public class QuoteShoutingService(
    QuoteProducer producer,
    QuoteService service,
    ILogger<QuoteShoutingService> logger) : IJob
{
    public async Task RunAsync(IJobExecutionContext context, CancellationToken token)
    {
        var id = Guid.CreateVersion7();
        var randomQuote = service.RetrieveRandomChuckNorrisQuote();
        
        logger.LogInformation("Sending random Chuck Norris quote: {Id}, \"{Quote}\"", id, randomQuote);

        await producer.ProduceAsync(id, randomQuote, token);
    }
}