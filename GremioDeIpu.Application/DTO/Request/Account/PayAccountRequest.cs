using System.ComponentModel.DataAnnotations;
using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Application.DTO.Request.Account;

public record PayAccountRequest(
    [Required(ErrorMessage = "A forma de pagamento é obrigatória.")]
    [EnumDataType(typeof(PaymentMethod), ErrorMessage = "Forma de pagamento inválida.")]
    PaymentMethod PaymentMethod,

    [Required(ErrorMessage = "O usuário responsável pelo pagamento é obrigatório.")]
    Guid PaidBy
);