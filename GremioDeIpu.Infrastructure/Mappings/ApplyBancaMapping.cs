using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class BancaMapping
{
    public static void ApplyBancaMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Banca>();

        e.ToTable("bancas");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Name).HasColumnName("name").IsRequired();
        e.Property(x => x.OwnerName).HasColumnName("owner_name");
        e.Property(x => x.AssemblerName).HasColumnName("assembler");
        e.Property(x => x.AssemblerId).HasColumnName("assembler_id");
        e.Property(x => x.Cpf).HasColumnName("cpf");
        e.Property(x => x.Rg).HasColumnName("rg");
        e.Property(x => x.Email).HasColumnName("email");
        e.Property(x => x.Phone).HasColumnName("phone");
        e.Property(x => x.Description).HasColumnName("description");
        e.Property(x => x.IsActive).HasColumnName("is_active");
        e.Property(x => x.IsEditable).HasColumnName("is_editable");
        e.Property(x => x.StartDate).HasColumnName("start_date");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");

        e.HasOne(x => x.Assembler)
            .WithMany(a => a.Bancas)
            .HasForeignKey(x => x.AssemblerId)
            .HasConstraintName("bancas_assembler_id_fkey");
    }
}