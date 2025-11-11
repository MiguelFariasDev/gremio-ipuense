namespace GremioDeIpu.Domain.Entities;

public class InventoryMovement : EntityBase
{
    public Guid ProductId { get; set; }
    public string MovementType { get; set; } // movement_type enum
    public int Quantity { get; set; }
    public int PreviousStock { get; set; }
    public int NewStock { get; set; }
    public DateTime MovementDate { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? DeliveredBy { get; set; }
    public string? ReceivedBy { get; set; }
    public string? Notes { get; set; }

    public InventoryProduct Product { get; set; } = null!;
}