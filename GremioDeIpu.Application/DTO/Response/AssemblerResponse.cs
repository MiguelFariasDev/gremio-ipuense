using GremioDeIpu.Domain.Entities;

namespace GremioDeIpu.Application.Records.Response;

public class AssemblerResponse : EntityBase
{
    public string Name { get; set; } = null!;
    public string Cpf { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public DateTime CreatedAt { get; set; }
}