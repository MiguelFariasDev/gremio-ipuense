namespace GremioDeIpu.Domain.Entities;

public class Banca : EntityBase
{
    public string Name { get; set; }
    public string? OwnerName { get; set; }
    public string? AssemblerName { get; set; }
    public Guid AssemblerId { get; set; }
    public string? Cpf { get; set; }
    public string? Rg { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public bool? IsEditable { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime CreatedAt { get; set; }

    public Assembler? Assembler { get; set; }
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}