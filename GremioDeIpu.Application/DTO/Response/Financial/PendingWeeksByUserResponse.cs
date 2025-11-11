namespace GremioDeIpu.Application.DTO.Response.Financial;

public record PendingWeeksByUserResponse(
    Guid UserId,
    string UserName,
    IReadOnlyList<PendingWeekInfo> PendingWeeks
);