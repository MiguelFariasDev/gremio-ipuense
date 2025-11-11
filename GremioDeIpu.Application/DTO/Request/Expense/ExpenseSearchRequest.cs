using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Application.DTO.Request.Expense;

public record ExpenseSearchRequest(
    DateTime? From,
    DateTime? To,
    PaymentMethod? PaymentMethod,
    string? ReceiverName
);