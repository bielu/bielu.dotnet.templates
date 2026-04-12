namespace bielu.dotnet.templates.Microservices.Solution.Aspire.Tests;

public class IntegrationTest1
{
    [Fact]
    public async Task GetApiServiceResourceRootReturnsOkStatusCode()
    {
        var appHost = await DistributedApplicationTestingBuilder
            .CreateAsync<Projects.bielu_dotnet_templates_Microservices_Solution_AppHost>();

        appHost.Services.ConfigureHttpClientDefaults(clientBuilder =>
        {
            clientBuilder.AddStandardResilienceHandler();
        });

        await using var app = await appHost.BuildAsync();

        var resourceNotificationService = app.Services
            .GetRequiredService<ResourceNotificationService>();

        await app.StartAsync();

        await resourceNotificationService
            .WaitForResourceAsync("apiservice", KnownResourceStates.Running)
            .WaitAsync(TimeSpan.FromSeconds(30));

        var httpClient = app.CreateHttpClient("apiservice");

        var response = await httpClient.GetAsync("/");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
