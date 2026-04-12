# bielu.dotnet.templates.Microservices.Solution

A .NET microservices solution template with Aspire orchestration, aligned with the bielu ecosystem.

## Features
- Aspire AppHost for orchestrating microservices
- ServiceDefaults with full OpenTelemetry (OTLP exporter)
- API microservice (Web API)
- Background Worker (Console service)
- Shared Core library for business logic
- Integration tests with Aspire.Hosting.Testing
- Unit tests with xUnit
- Bielu static code analyzers
- Centralized package management

## Getting Started
```shell
dotnet new bielumicroservicesln -n MyMicroservices
```

## License
MIT - See [LICENSE](LICENSE) for details.

## Author
Arkadiusz Biel (@bielu)
