using System.ComponentModel.DataAnnotations;

namespace GremioDeIpu.Application.Records.Request;

public record CreateAccountPayableRequest(
    [Required(ErrorMessage = "O favorecido é obrigatório.")]
    [StringLength(150, ErrorMessage = "O favorecido deve ter no máximo {1} caracteres.")]
    string ReceiverName,

    [Required(ErrorMessage = "A descrição é obrigatória.")]
    [StringLength(500, ErrorMessage = "A descrição deve ter no máximo {1} caracteres.")]
    string Description,

    [Required(ErrorMessage = "O valor é obrigatório.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero.")]
    decimal Amount,

    [Required(ErrorMessage = "A data de vencimento é obrigatória.")]
    DateTime DueDate,

    [Required(ErrorMessage = "O usuário criador é obrigatório.")]
    Guid CreatedBy
);