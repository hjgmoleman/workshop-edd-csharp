using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Workshop.Edd.Client.ChuckNorris.Configuration;
using Workshop.Edd.Models;

namespace Workshop.Edd.Client.ChuckNorris.Services;

internal sealed class QuoteConsumer(IOptions<KafkaOptions> options) : BackgroundService
{
    private readonly KafkaOptions _options = options.Value;
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // prevent blocking startup
        await Task.Yield();

        var consumerConfig = GetConsumerConfig();
        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();

        try
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                
            }
        }
        finally
        {
            consumer.Close();
        }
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
