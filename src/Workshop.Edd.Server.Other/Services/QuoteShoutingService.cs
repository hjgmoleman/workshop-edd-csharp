using Microsoft.Extensions.Logging;
using NCronJob;

namespace Workshop.Edd.Server.Other.Services;

public class QuoteShoutingService(
    QuoteProducer producer,
    QuoteService service,
    ILogger<QuoteShoutingService> logger) : IJob
{
    public async Task RunAsync(IJobExecutionContext context, CancellationToken token)
    {
        var id = Guid.CreateVersion7();
        var randomQuote = service.RetrieveRandomOtherQuote();
        
        logger.LogInformation("Sending random Other quote: {Id}, \"{Quote}\"", id, randomQuote);

        await producer.ProduceAsync(id, randomQuote, token);
    }
}