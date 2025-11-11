namespace GremioDeIpu.Application.DTO.Request;

public record PendingWeeksByUserReportRequest(
    Guid UserId,
    DateTime? From,
    DateTime? To
);