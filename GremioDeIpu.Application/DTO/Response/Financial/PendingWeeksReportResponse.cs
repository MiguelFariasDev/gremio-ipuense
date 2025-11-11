namespace GremioDeIpu.Application.DTO.Response.Financial;

public record PendingWeekInfo(
    DateTime WeekStart,
    DateTime WeekEnd
);

public record PendingWeeksReportResponse(
    Guid UserId,
    string UserName,
    IReadOnlyList<PendingWeekInfo> PendingWeeks
);