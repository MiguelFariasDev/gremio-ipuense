namespace GremioDeIpu.Domain.Entities;

public class MiscRevenue : EntityBase
{
    public decimal Amount { get; set; }
    public string PaymentMethod { get; set; }
    public string Description { get; set; }
    public DateTime RevenueDate { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}