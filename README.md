❤️ This project is royalty free and open source, so if you using and love it, you can support it by becoming [Github sponsor](https://github.com/sponsors/bielu) ❤️

# Bielu .NET Templates

A collection of .NET templates aligned with the bielu ecosystem, featuring Aspire orchestration, OpenTelemetry observability, and static code analyzers.

## Installation

```shell
dotnet new install Bielu.Dotnet.Templates
```

## Available Templates

### Solution Templates

| Template | Short Name | Description |
|----------|-----------|-------------|
| Bielu Solution for Aspire Application | `bieluaspiresln` | Full Aspire solution with Web (Blazor), API, Core, and test projects |
| Bielu Solution for Library | `bielulibsln` | Library solution with project and unit tests |
| Bielu Solution for Microservices | `bielumicroservicesln` | Microservices solution with API, Worker, Core, and Aspire orchestration |

### Project Templates

| Template | Short Name | Description |
|----------|-----------|-------------|
| Bielu Microservice Project | `bielumicroserviceproj` | Web API microservice with OpenTelemetry |
| Bielu Web Blazor Project | `bieluwebproj` | Blazor Server web project with OpenTelemetry |
| Bielu Console App Project | `bieluconsoleproj` | Console worker service with OpenTelemetry |

## Usage

```shell
# Create a new library solution
dotnet new bielulibsln -n MyLibrary

# Create a new web solution with Aspire
dotnet new bieluaspiresln -n MyWebApp

# Create a new microservices solution
dotnet new bielumicroservicesln -n MyMicroservices

# Add a microservice project to an existing solution
dotnet new bielumicroserviceproj -n MyApi

# Add a Blazor web project
dotnet new bieluwebproj -n MyWeb

# Add a console worker project
dotnet new bieluconsoleproj -n MyWorker
```

## Features

All templates include:
- **Bielu Static Code Analyzers** for consistent code quality
- **Centralized package management** via `Directory.Packages.props`
- **Centralized versioning** via `version.props`
- **.NET 10.0** target framework

Solution templates additionally include:
- **Directory.Build.props** with bielu ecosystem metadata
- **xUnit** test projects with code coverage

Aspire/Microservices solution templates include:
- **Aspire AppHost** for service orchestration
- **ServiceDefaults** with full OpenTelemetry setup (OTLP exporter)
- **Health checks** and **service discovery**
- **HTTP resilience** handlers
- **Aspire integration tests**

Project templates include:
- **Standalone OpenTelemetry** setup with OTLP exporter
- **Commented ServiceDefaults reference** for easy Aspire integration

## License

MIT - See [LICENSE](LICENSE) for details.

## Author

Arkadiusz Biel (@bielu)
