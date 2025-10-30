using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Workshop.Edd.Models;

namespace Workshop.Edd.Client.Services;

internal sealed class QuoteConsumer(
    IConsumer<string, string> consumer, 
    QuoteService service,
    ILogger<QuoteConsumer> logger
    ) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // prevent blocking startup
        await Task.Yield();

        consumer.Subscribe("quotes");
        
        var i = 0;
        while (!stoppingToken.IsCancellationRequested)
        {
            var consumeResult = consumer.Consume(stoppingToken);
            var quoteEvent = QuoteEvent.FromJson(consumeResult.Message.Value);
            
            switch (quoteEvent.Type)
            {
                case QuoteType.ChuckNorris:
                    service.ProcessChuckNorrisQuote(quoteEvent);
                    break;
                case QuoteType.Other:
                default:
                    service.ProcessOtherQuote(quoteEvent);
                    break;
            }
            
            logger.LogInformation("Consuming Result: {Key} - {Value}", consumeResult.Message.Key, consumeResult.Message.Value);

            if (i++ % 10 == 0)
            {
                consumer.Commit();
            }
        }
        
        consumer.Close();
    }
}
