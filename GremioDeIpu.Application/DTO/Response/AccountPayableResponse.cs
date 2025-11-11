using GremioDeIpu.Domain.Entities;
using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Application.Records.Response;

public class AccountPayableResponse : EntityBase
{
    public string ReceiverName { get; set; } = null!;
    public string Description { get; set; } = null!;
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public Status Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime? PaidAt { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
}