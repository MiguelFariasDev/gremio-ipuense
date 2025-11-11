using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class InventoryCategoryMapping
{
    public static void ApplyInventoryCategoryMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<InventoryCategory>();

        e.ToTable("inventory_categories");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id)
            .HasColumnName("id");

        e.Property(x => x.CategoryName)
            .HasColumnName("category_name")
            .IsRequired();

        e.Property(x => x.Description)
            .HasColumnName("description");

        e.Property(x => x.CreatedAt)
            .HasColumnName("created_at");
    }
}