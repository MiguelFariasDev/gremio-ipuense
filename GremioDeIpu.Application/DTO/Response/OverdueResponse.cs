// Application/Records/Response/BancaOverdueWeeksResponse.cs
namespace GremioDeIpu.Application.DTO.Response;

public record BancaOverdueWeeksResponse(
    Guid BancaId,
    string Name,
    int PendingWeeksCount,
    IReadOnlyList<int> OverdueWeeks
);