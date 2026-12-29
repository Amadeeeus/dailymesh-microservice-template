# Changelog

## [1.1.0] [29-12-2026]

### Added

- Optional Entity Framework Core integration.
- Optional Dapper integration.
- Support for stateless microservices without database dependencies.
- Russian localization for template parameters.
- IDE-specific template configuration.
- GitHub Actions validation matrix covering six template configurations.
- Author contact information in README.

### Changed

- Entity Framework Core and Dapper are disabled by default.
- PostgreSQL infrastructure is included only when required.
- Transactional Inbox and Outbox require both Kafka and Entity Framework Core.
- Improved conditional generation of infrastructure components and configuration files.

### Fixed

- Template generation errors caused by dependent parameters.
- Compilation errors when optional infrastructure components are disabled.
- Database configuration validation in stateless services.
- High-severity vulnerabilities in transitive NuGet dependencies.

## [1.0.0]

### Added

- Initial public release of DailyMesh Microservice Template.
- .NET 10 and FastEndpoints with Vertical Slice Architecture.
- PostgreSQL, Entity Framework Core and Dapper.
- Kafka messaging with Transactional Inbox and Outbox.
- Redis caching.
- HTTP resilience policies.
- OpenTelemetry observability.
- JWT authentication.
- Docker and Docker Compose configuration.
- GitHub Actions CI/CD.
- xUnit and Moq test project.
- NuGet template distribution.