using Microsoft.Extensions.Logging;
using Workshop.Edd.Models;

namespace Workshop.Edd.Client.Services;

public class QuoteService(ILogger<QuoteService> logger)
{
    public void ProcessChuckNorrisQuote(QuoteEvent quoteEvent)
    {
        logger.LogInformation("Processing Chuck Norris quote {Quote}", quoteEvent.Quote);
    }

    public void ProcessOtherQuote(QuoteEvent quoteEvent)
    {
        logger.LogInformation("Processing other quote {Quote}", quoteEvent.Quote);
    }
}