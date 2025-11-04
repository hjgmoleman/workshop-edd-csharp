namespace Workshop.Edd.Client.ChuckNorris.Configuration;

public class KafkaOptions
{
    public string Server { get; set; } = string.Empty;
    public string? Topic { get; set; }
}