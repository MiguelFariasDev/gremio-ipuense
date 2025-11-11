using System.ComponentModel.DataAnnotations;

namespace GremioDeIpu.Application.Records.Request;

public class AssemblerRequest
{
    [Required(ErrorMessage = "O nome do montador é obrigatório")]
    [StringLength(150, ErrorMessage = "O nome deve ter no mínimo 4 caracteres", MinimumLength = 4 )]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "O CPF é obrigatório!")]
    [StringLength(11, ErrorMessage = "O CPF deve conter 11 caracteres")]
    [RegularExpression(@"^\d{3}\.?\d{3}\.?\d{3}\-?\d{2}$",
        ErrorMessage = "CPF inválido.")]
    public string Cpf { get; set; } = null!;
    
    [RegularExpression(@"^\(?\d{2}\)?\s?\d{5}\-?\d{4}$",
        ErrorMessage = "Telefone inválido. Formato esperado: (DD) 9XXXX-XXXX")]
    [Required(ErrorMessage = "O número de telefone é obrigatório")]
    public string Phone { get; set; }
    
    [EmailAddress(ErrorMessage = "Endereço de e-mail inválido")]
    public string? Email { get; set; }
}