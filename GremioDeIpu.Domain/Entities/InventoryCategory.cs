namespace GremioDeIpu.Domain.Entities;

public class InventoryCategory : EntityBase
{
    public string CategoryName { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<InventoryProduct> Products { get; set; } = new List<InventoryProduct>();
}