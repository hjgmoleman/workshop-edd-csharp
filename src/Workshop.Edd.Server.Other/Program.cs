using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NCronJob;
using Workshop.Edd.Server.Other.Services;

var builder = Host.CreateApplicationBuilder(args);
builder.AddServiceDefaults();
builder.Services.AddSingleton<QuoteProducer>();
builder.Services.AddSingleton<QuoteService>();
builder.AddKafkaProducer<string, string>("kafka");

// configure scheduled jobs
builder.Services.AddNCronJob(options =>
{
    options.AddJob<QuoteShoutingService>(job => job.WithCronExpression("0/10 * * * * *"));
});

var app = builder.Build();
app.Run();