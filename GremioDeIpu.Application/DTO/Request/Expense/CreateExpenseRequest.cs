using System.ComponentModel.DataAnnotations;
using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Application.DTO.Request.Expense;

public record CreateExpenseRequest(
    [Required, StringLength(150)] string ReceiverName,
    [Required, StringLength(300)] string Description,
    [Required, Range(0.01, double.MaxValue)] decimal Amount,
    [Required] PaymentMethod PaymentMethod,
    [Required] Guid CreatedBy
);