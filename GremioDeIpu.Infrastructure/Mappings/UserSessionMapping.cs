using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class UserSessionMapping
{
    public static void ApplyUserSessionMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<UserSession>();

        e.ToTable("user_sessions");

        e.HasKey(x => x.Id);

        e.Property(x => x.UserId)
            .HasColumnName("user_id");

        e.Property(x => x.SessionToken)
            .HasColumnName("session_token")
            .IsRequired();

        e.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        e.Property(x => x.ExpiresAt)
            .HasColumnName("expires_at");

        e.Property(x => x.LastActivity)
            .HasColumnName("last_activity");

        e.HasOne(x => x.User)
            .WithMany(u => u.UserSessions)
            .HasForeignKey(x => x.UserId)
            .HasConstraintName("user_sessions_user_id_fkey");
    }
}