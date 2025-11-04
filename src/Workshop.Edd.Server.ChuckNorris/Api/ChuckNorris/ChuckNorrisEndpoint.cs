namespace Workshop.Edd.Server.ChuckNorris.Api.ChuckNorris;

public static class ChuckNorrisEndpoint
{
    public static void MapChuckNorris(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("chucknorris/quote", async (IChuckNorrisResource resource) =>
        {
            var joke = await resource.GetRandomJokeAsync();
            
            return TypedResults.Ok(joke);
        });
    }
}