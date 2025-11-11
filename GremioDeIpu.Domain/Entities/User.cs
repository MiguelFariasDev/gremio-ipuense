using GremioDeIpu.Domain.Enums;

namespace GremioDeIpu.Domain.Entities;

public class User : EntityBase
{
    public string Name { get; set; }
    public bool IsAdmin { get; set; }
    public string Password { get; set; }
    public UserType UserType { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<UserSession> UserSessions { get; set; } = new List<UserSession>();
    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}