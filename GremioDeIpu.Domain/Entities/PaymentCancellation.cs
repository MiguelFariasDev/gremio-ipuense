namespace GremioDeIpu.Domain.Entities;

public class PaymentCancellation : EntityBase
{
    public string PaymentId { get; set; }
    public string BancaName { get; set; }
    public string UserName { get; set; }
    public string PaymentMethod { get; set; }
    public decimal OriginalAmount { get; set; }
    public string Reason { get; set; }
    public string WeekInfo { get; set; }
    public string CancelledBy { get; set; }
    public DateTime CancelledAt { get; set; }
    public DateTime CreatedAt { get; set; }
}