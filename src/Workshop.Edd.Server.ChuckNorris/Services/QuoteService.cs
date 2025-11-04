using Workshop.Edd.Server.ChuckNorris.Api.ChuckNorris;

namespace Workshop.Edd.Server.ChuckNorris.Services;

public class QuoteService(IChuckNorrisResource resource, ILogger<QuoteService> logger)
{
    private readonly List<string> _chuckNorrisQuotes = new ();

    public async Task InitializeAsync(CancellationToken cancellationToken)
    {
        await CollectChuckNorrisJokes(10);
    }
    
    public string RetrieveRandomChuckNorrisQuote() 
    {
        var randomIndex = new Random().Next(_chuckNorrisQuotes.Count);
        var randomQuote = _chuckNorrisQuotes[randomIndex];

        logger.LogInformation("Retrieved random Chuck Norris quote: \"{Quote}\"", randomQuote);
        
        return randomQuote;
    }
    
    private async Task CollectChuckNorrisJokes(int numberOfJokes)
    {
        logger.LogInformation("Collecting {NumberOfJokes} Chuck Norris jokes from the internet...", numberOfJokes);
        
        for (var counter = 0; counter < numberOfJokes; counter++) {
            var joke = await resource.GetRandomJokeAsync();
            StoreChuckNorrisJoke(joke);
        }
        
        logger.LogInformation("Collecting Chuck Norris jokes completed!");
    }

    private void StoreChuckNorrisJoke(Joke joke) 
    {
        logger.LogInformation("Adding ChuckNorris joke to quotes: \"{Joke}\"", joke.Value);
        _chuckNorrisQuotes.Add(joke.Value);
    }
}