namespace GremioDeIpu.Application.DTO.Response;

public record MiscRevenueResponse(
    Guid Id,
    string Description,
    decimal Amount,
    Guid CreatedBy,
    DateTime CreatedAt
);