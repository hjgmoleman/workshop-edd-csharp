using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Workshop.Edd.Models;

namespace Workshop.Edd.Client.ChuckNorris.Services;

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
        
        while (!stoppingToken.IsCancellationRequested)
        {
            var consumeResult = consumer.Consume(stoppingToken);
            if (ShouldProcess(consumeResult.Message))
            {
                var quoteEvent = QuoteEvent.FromJson(consumeResult.Message.Value);

                service.ProcessChuckNorrisQuote(quoteEvent);
            }

            logger.LogInformation("Consuming Result: {Key} - {Value}", consumeResult.Message.Key, consumeResult.Message.Value);
        }
        
        consumer.Close();
    }

    private static bool ShouldProcess(Message<string, string> message)
    {
        var quoteTypeHeader = message.Headers
            .FirstOrDefault(x => x.Key == "quote-type");

        return (quoteTypeHeader is not null) &&
               System.Text.Encoding.UTF8.GetString(quoteTypeHeader.GetValueBytes()) == nameof(QuoteType.ChuckNorris);
    }
}
