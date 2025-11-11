using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class AssemblerMapping
{
    public static void ApplyAssemblerMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Assembler>();

        e.ToTable("assemblers");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Name).HasColumnName("name").IsRequired();
        e.Property(x => x.Cpf).HasColumnName("cpf");
        e.Property(x => x.Email).HasColumnName("email");
        e.Property(x => x.Phone).HasColumnName("phone");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
    }
}