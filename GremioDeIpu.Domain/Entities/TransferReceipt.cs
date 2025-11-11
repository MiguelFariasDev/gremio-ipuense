using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Domain.Entities;

public class TransferReceipt : EntityBase
{
    public decimal Amount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string Description { get; set; }
    public DateTime TransferDate { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}