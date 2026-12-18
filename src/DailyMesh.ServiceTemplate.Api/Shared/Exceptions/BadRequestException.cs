namespace DailyMesh.ServiceTemplate.Api.Shared.Exceptions;

public sealed class BadRequestException(string message): Exception(message);