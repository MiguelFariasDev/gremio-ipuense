namespace GremioDeIpu.Application.DTO.Request.Transfers;

public record TransferReceiptSearchRequest(
    DateTime? From,
    DateTime? To,
    string? ReferenceCode
);