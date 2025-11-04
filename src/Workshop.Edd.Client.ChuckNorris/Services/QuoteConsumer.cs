using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Workshop.Edd.Client.ChuckNorris.Configuration;
using Workshop.Edd.Models;

namespace Workshop.Edd.Client.ChuckNorris.Services;

internal sealed class QuoteConsumer(
    IOptions<KafkaOptions> options, 
    QuoteService service,
    ILogger<QuoteConsumer> logger
    ) : BackgroundService
{
    private readonly KafkaOptions _options = options.Value;
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // prevent blocking startup
        await Task.Yield();

        var consumerConfig = GetConsumerConfig();
        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
            
        consumer.Subscribe(_options.Topic);

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var result = consumer.Consume(stoppingToken);
                if (ShouldProcess(result.Message))
                {
                    var quoteEvent = QuoteEvent.FromJson(result.Message.Value);
                    service.ProcessChuckNorrisQuote(quoteEvent);
                }
                
                logger.LogInformation("Consuming Result: {Key} - {Value}", result.Message.Key, result.Message.Value);
            }
        }
        finally
        {
            // Ensure the consumer leaves the group cleanly and final offsets are committed.
            consumer.Close();
        }
    }

    private static bool ShouldProcess(Message<string, string> message)
    {
        var quoteTypeHeader = message.Headers
            .FirstOrDefault(x => x.Key == "quote-type");

        return (quoteTypeHeader is not null) &&
               System.Text.Encoding.UTF8.GetString(quoteTypeHeader.GetValueBytes()) == nameof(QuoteType.ChuckNorris);
    }

    private ConsumerConfig GetConsumerConfig()
    {
        return new ConsumerConfig
        {
            GroupId = "quotes-consumer-group",
            BootstrapServers = _options.Server,
            // Note: The AutoOffsetReset property determines the start offset in the event
            // there are not yet any committed offsets for the consumer group for the
            // topic/partitions of interest. By default, offsets are committed
            // automatically, so in this example, consumption will only start from the
            // earliest message in the topic 'my-topic' the first time you run the program.
            AutoOffsetReset = AutoOffsetReset.Earliest
        };
    }
}
