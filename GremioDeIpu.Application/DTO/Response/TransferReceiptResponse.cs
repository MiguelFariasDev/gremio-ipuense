namespace GremioDeIpu.Application.DTO.Response;

public record TransferReceiptResponse(
    Guid Id,
    string Description,
    decimal Amount,
    string? ReferenceCode,
    Guid CreatedBy,
    DateTime CreatedAt
);