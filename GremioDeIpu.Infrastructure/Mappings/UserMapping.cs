using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class UserMapping
{
    public static void ApplyUserMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<User>();

        e.ToTable("users");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id)
            .HasColumnName("id");

        e.Property(x => x.Name)
            .HasColumnName("name")
            .IsRequired();

        e.Property(x => x.Password)
            .HasColumnName("password")
            .IsRequired();

        e.Property(x => x.IsAdmin)
            .HasColumnName("is_admin");

        e.Property(x => x.UserType)
            .HasColumnName("user_type")
            .HasConversion<string>();

        e.Property(x => x.CreatedAt)
            .HasColumnName("created_at");
    }
}