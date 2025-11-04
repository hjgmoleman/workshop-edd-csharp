using Microsoft.Extensions.Logging;
using Workshop.Edd.Models;

namespace Workshop.Edd.Client.Other.Services;

public class QuoteService(ILogger<QuoteService> logger)
{
    public void ProcessOtherQuote(QuoteEvent quoteEvent)
    {
        logger.LogInformation("Processing other quote {Quote}", quoteEvent.Quote);
    }
}