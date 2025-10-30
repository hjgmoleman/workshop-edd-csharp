using NCronJob;
using Workshop.Edd.Models;

namespace Workshop.Edd.Server.Services;

public class ChuckNorrisQuoteShoutingService(
    QuoteProducer producer,
    QuoteService service,
    ILogger<ChuckNorrisQuoteShoutingService> logger) : IJob
{
    public async Task RunAsync(IJobExecutionContext context, CancellationToken token)
    {
        var id = Guid.CreateVersion7();
        var randomQuote = service.RetrieveRandomChuckNorrisQuote();
        var @event = new QuoteEvent
        {
            Quote = randomQuote,
            Type = QuoteType.ChuckNorris,
            DateTime = DateTimeOffset.UtcNow
        };

        logger.LogInformation("Sending random Chuck Norris quote: {Id}, \"{Quote}\"", id, randomQuote);

        await producer.ProduceAsync(id, @event, token);
    }
}