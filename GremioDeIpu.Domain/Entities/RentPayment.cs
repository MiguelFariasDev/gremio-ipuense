using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Domain.Entities;

public class RentPayment : EntityBase
{
    public Guid RentPointId { get; set; }
    public decimal PaymentAmount { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public DateTime PaymentDate { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Description { get; set; }
    public RentPoint RentPoint { get; set; }
}