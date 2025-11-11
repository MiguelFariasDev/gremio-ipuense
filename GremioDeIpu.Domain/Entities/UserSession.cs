namespace GremioDeIpu.Domain.Entities;

public class UserSession : EntityBase
{
    public string SessionToken { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime LastActivity { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; }
}