using NCronJob;
using Refit;
using Workshop.Edd.Server.Api.ChuckNorris;
using Workshop.Edd.Server.Initialization;
using Workshop.Edd.Server.Services;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults & Aspire client integrations.
builder.AddServiceDefaults();
builder.Services.AddSingleton<QuoteProducer>();
builder.Services.AddSingleton<QuoteService>();
builder.AddKafkaProducer<string, string>("kafka");

// configure scheduled jobs
builder.Services.AddNCronJob(options =>
{
    options.AddJob<ChuckNorrisQuoteShoutingService>(job => job.WithCronExpression("0/15 * * * * *"));
    options.AddJob<OtherQuoteShoutingService>(job => job.WithCronExpression("0/10 * * * * *"));
});

builder.Services.AddRefitClient<IChuckNorrisResource>()
    .ConfigureHttpClient(client => { 
        var baseUrl = builder.Configuration["ChuckNorrisApi:BaseUrl"] ?? throw new ApplicationException("ChuckNorrisApi:BaseUrl configuration is missing");
        client.BaseAddress = new Uri(baseUrl);
    });

// Add services to the container.
builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapChuckNorris();
app.MapDefaultEndpoints();

await app.Services.ExecuteAsync(Init.InitializeJokes);

app.Run();
