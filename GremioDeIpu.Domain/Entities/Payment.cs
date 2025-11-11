namespace GremioDeIpu.Domain.Entities;

public class Payment : EntityBase
{
    public Guid UserId { get; set; }
    public Guid BancaId { get; set; }
    public decimal Amount { get; set; }
    public bool IsCancelled { get; set; }
    public bool IsRecadastramento { get; set; }
    public DateTime PaymentDate { get; set; }
    public int WeekNumber { get; set; }
    public int WeekYear { get; set; }
    public string PaymentMethod { get; set; } = null!;
    public string? RecadastramentoPeriod { get; set; }
    public Guid? PaymentGroupId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public Guid? CancelledBy { get; set; }

    public Banca Banca { get; set; } = null!;
    public User User { get; set; } = null!;
}