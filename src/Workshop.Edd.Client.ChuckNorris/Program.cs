using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Workshop.Edd.Client.ChuckNorris.Configuration;
using Workshop.Edd.Client.ChuckNorris.Services;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.Configure<KafkaOptions>(cfg =>
{
   builder.Configuration.GetSection("Kafka").Bind(cfg);
});

builder.Services.AddHostedService<QuoteConsumer>();
builder.Services.AddTransient<QuoteService>();

var app = builder.Build();
app.Run();
