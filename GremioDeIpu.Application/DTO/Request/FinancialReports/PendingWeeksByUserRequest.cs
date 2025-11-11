namespace GremioDeIpu.Application.DTO.Request;

public record PendingWeeksRequest(
    DateTime? From,
    DateTime? To
);