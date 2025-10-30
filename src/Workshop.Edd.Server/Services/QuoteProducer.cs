using Confluent.Kafka;
using Workshop.Edd.Models;

namespace Workshop.Edd.Server.Services;

public sealed class QuoteProducer(IProducer<string, string> producer)
{
    public async Task ProduceAsync(Guid id, QuoteEvent @event, CancellationToken cancellationToken)
    {
        await producer.ProduceAsync("quotes", new Message<string, string>
        {
            Key = id.ToString(),
            Value = @event.ToJson()
        }, cancellationToken);
    }
}