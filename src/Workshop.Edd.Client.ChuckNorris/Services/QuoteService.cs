using Microsoft.Extensions.Logging;
using Workshop.Edd.Models;

namespace Workshop.Edd.Client.ChuckNorris.Services;

public class QuoteService(ILogger<QuoteService> logger)
{
    public void ProcessChuckNorrisQuote(QuoteEvent quoteEvent)
    {
        logger.LogInformation("Processing Chuck Norris quote {Quote}", quoteEvent.Quote);
    }
}