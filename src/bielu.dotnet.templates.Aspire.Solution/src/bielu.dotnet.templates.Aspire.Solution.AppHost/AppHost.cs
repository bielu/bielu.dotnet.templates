var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.bielu_dotnet_templates_Aspire_Solution_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.bielu_dotnet_templates_Aspire_Solution_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
