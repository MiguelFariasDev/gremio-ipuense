namespace GremioDeIpu.Domain.Entities;

public class CancellationAudit
{
    public Guid Id { get; set; }
    public string EntityType { get; set; } = null!; 
    public Guid EntityId { get; set; }
    public string Reason { get; set; } = null!;
    public Guid PerformedBy { get; set; }
    public DateTime PerformedAt { get; set; }
}