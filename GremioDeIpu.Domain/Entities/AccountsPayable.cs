using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Domain.Entities;

public class AccountsPayable : EntityBase
{
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public string ReceiverName { get; set; }
    public string Description { get; set; }
    public Status Status { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
}