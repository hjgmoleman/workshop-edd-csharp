using System.Text.Json;
using System.Text.Json.Serialization;

namespace Workshop.Edd.Models;

public class QuoteEvent
{
    [JsonPropertyName("quote")]
    public string? Quote { get; set; }
    
    [JsonPropertyName("type")]
    public QuoteType Type { get; set; }
    
    [JsonPropertyName("dateTime")]
    public DateTimeOffset DateTime { get; set; }
    
    public static QuoteEvent FromJson(string json) => 
        JsonSerializer.Deserialize<QuoteEvent>(json) ?? throw new JsonException("Failed to deserialize QuoteEvent from JSON.");
    
    public string ToJson() => JsonSerializer.Serialize(this);
}