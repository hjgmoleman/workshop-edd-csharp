using Refit;

namespace Workshop.Edd.Server.ChuckNorris.Api.ChuckNorris;

public interface IChuckNorrisResource
{
    [Get("/jokes/random")]
    Task<Joke> GetRandomJokeAsync();
}