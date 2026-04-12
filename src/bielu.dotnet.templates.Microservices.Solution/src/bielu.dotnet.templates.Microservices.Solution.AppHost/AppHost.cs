var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.bielu_dotnet_templates_Microservices_Solution_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

var worker = builder.AddProject<Projects.bielu_dotnet_templates_Microservices_Solution_Worker>("worker");

builder.Build().Run();
