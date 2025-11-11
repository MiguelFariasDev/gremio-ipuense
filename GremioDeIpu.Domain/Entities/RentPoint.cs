namespace GremioDeIpu.Domain.Entities;

public class RentPoint : EntityBase
{
    public string PointName { get; set; }
    public decimal MonthlyRentAmount { get; set; }
    public int CurrentMonth { get; set; }
    public int CurrentYear { get; set; }
    public bool IsActive { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}