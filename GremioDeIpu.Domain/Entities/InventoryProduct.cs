namespace GremioDeIpu.Domain.Entities;

public class InventoryProduct : EntityBase
{
    public string ProductCode { get; set; }
    public string ProductName { get; set; }
    public string UnitOfMeasure { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CategoryId { get; set; }
    public string? Description { get; set; }
    public int CurrentStock { get; set; }
    public int MinimumStock { get; set; }
    public bool IsActive { get; set; }
    public DateTime UpdatedAt { get; set; }

    public InventoryCategory? Category { get; set; }
    public ICollection<InventoryMovement> Movements { get; set; } = new List<InventoryMovement>();
}