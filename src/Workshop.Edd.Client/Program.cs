using Confluent.Kafka;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Workshop.Edd.Client.Services;

var builder = Host.CreateApplicationBuilder(args);
builder.AddKafkaConsumer<string, string>("kafka", static options =>
{
   options.Config.EnableAutoCommit = false;
   options.Config.GroupId = "quotes-consumers";
   options.Config.AutoOffsetReset = AutoOffsetReset.Earliest;
});

builder.Services.AddHostedService<QuoteConsumer>();
builder.Services.AddTransient<QuoteService>();

var app = builder.Build();
app.Run();
