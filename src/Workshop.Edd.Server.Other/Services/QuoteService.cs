namespace Workshop.Edd.Server.Other.Services;

public class QuoteService()
{
    public string RetrieveRandomOtherQuote() {
        var randomNumber = new Random().Next(100);
        return $"Some stupid other quote with number '{randomNumber}'";
    }
}