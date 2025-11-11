using System.ComponentModel.DataAnnotations;

namespace GremioDeIpu.Application.DTO.Request.Transfers;

public record CreateTransferReceiptRequest(
    [Required, StringLength(300)] string Description,
    [Required, Range(0.01, double.MaxValue)] decimal Amount,
    string? ReferenceCode,
    [Required] Guid CreatedBy
);