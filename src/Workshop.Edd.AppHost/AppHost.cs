var builder = DistributedApplication.CreateBuilder(args);

var kafka = builder
    .AddKafka("kafka")
    .WithKafkaUI();

var server = builder.AddProject<Projects.Workshop_Edd_Server>("server")
    .WithHttpHealthCheck("/health")
    .WithReference(kafka)
    .WaitFor(kafka);

var client = builder.AddProject<Projects.Workshop_Edd_Client>("client")
    .WithExternalHttpEndpoints()
    .WithReference(server)
    .WithReference(kafka)
    .WaitFor(kafka)
    .WaitFor(server);

builder.Build().Run();