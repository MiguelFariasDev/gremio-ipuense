namespace GremioDeIpu.Application.DTO.Response;

public record CancellationAuditResponse(
    Guid Id,
    string EntityType,
    Guid EntityId,
    string Reason,
    Guid PerformedBy,
    DateTime PerformedAt
);