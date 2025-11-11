namespace GremioDeIpu.Domain.Entities;

public class Assembler : EntityBase
{
    public string Name { get; set; }
    public string? Cpf { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Banca> Bancas { get; set; } = new List<Banca>();
}