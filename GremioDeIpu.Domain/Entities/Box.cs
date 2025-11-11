namespace GremioDeIpu.Domain.Entities;

public class Box : EntityBase
{
    public string BoxNumber { get; set; }
    public int CurrentMonth { get; set; }
    public int CurrentYear { get; set; }
    public decimal MonthlyRentAmount { get; set; }
    public bool IsActive { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<BoxPayment> BoxPayments { get; set; } = new List<BoxPayment>();
}