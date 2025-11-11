namespace GremioDeIpu.Domain.Entities;

public class BoxPayment : EntityBase
{
    public Guid BoxId { get; set; }
    public decimal PaymentAmount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethod { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Description { get; set; }

    public Box Box { get; set; }
}