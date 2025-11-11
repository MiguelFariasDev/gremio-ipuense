using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Domain.Entities;

public class ParkingPayment : EntityBase
{
    public decimal Amount { get; set; }
    public string Plate { get; set; }
    public VehicleType VehicleType { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public DateTime PaymentDate { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}