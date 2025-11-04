var builder = DistributedApplication.CreateBuilder(args);

var kafka = builder
    .AddKafka("kafka")
    .WithKafkaUI();

var serverChuckNorris = builder.AddProject<Projects.Workshop_Edd_Server_ChuckNorris>("serverChuckNorris")
    .WithHttpHealthCheck("/health")
    .WithReference(kafka)
    .WaitFor(kafka);

var clientChuckNorris = builder.AddProject<Projects.Workshop_Edd_Client_ChuckNorris>("clientChuckNorris")
    .WithReference(serverChuckNorris)
    .WithReference(kafka)
    .WaitFor(kafka)
    .WaitFor(serverChuckNorris);

var serverOther = builder.AddProject<Projects.Workshop_Edd_Server_Other>("serverOther")
    .WithReference(kafka)
    .WaitFor(kafka);

var clientOther = builder.AddProject<Projects.Workshop_Edd_Client_Other>("clientOther")
    .WithReference(serverOther)
    .WithReference(kafka)
    .WaitFor(kafka)
    .WaitFor(serverOther);

builder.Build().Run();