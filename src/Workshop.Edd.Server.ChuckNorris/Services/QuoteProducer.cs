using Confluent.Kafka;
using Workshop.Edd.Models;

namespace Workshop.Edd.Server.ChuckNorris.Services;

public sealed class QuoteProducer(IProducer<string, string> producer)
{
    private static readonly byte[] QuotType = System.Text.Encoding.UTF8.GetBytes(nameof(QuoteType.ChuckNorris));
    
    public async Task ProduceAsync(Guid id, string quote, CancellationToken cancellationToken)
    {
        var @event = new QuoteEvent
        {
            Quote = quote
        };
        
        await producer.ProduceAsync("quotes", new Message<string, string>
        {
            Key = id.ToString(),
            Value = @event.ToJson(),
            Headers = [
                new Header("quote-type", QuotType)
            ]
        }, cancellationToken);
    }
}