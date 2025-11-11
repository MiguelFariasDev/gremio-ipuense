namespace GremioDeIpu.Application.DTO.Request;

public record CancellationAuditSearchRequest(
    string? EntityType,
    DateTime? From,
    DateTime? To
);