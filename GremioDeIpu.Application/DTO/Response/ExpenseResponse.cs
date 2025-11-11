using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Application.DTO.Response;

public record ExpenseResponse(
    Guid Id,
    string ReceiverName,
    string Description,
    decimal Amount,
    PaymentMethod PaymentMethod,
    Guid CreatedBy,
    DateTime CreatedAt
);