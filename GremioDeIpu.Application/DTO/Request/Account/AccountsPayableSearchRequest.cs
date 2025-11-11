using System.ComponentModel.DataAnnotations;
using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Application.Records.Request;

public class AccountsPayableSearchRequest
{
    public void Validate()
    {
        if (DueDateTo > DateTime.Now)
            throw new ArgumentException("A data inicial não pode ser uma data futura");
    }
    
    [EnumDataType(typeof(Status), ErrorMessage = "Status inválido")]
    public Status Status  { get; set; }

    [Required(ErrorMessage = "A data inicial é obrigatória")]
    public DateTime DueDateFrom  { get; set; }

    public DateTime DueDateTo { get;  set; }
    
}