using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Domain.Entities;

public class Expense : EntityBase
{
    public decimal Amount { get; set; }
    public string ReceiverName { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string Description { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}