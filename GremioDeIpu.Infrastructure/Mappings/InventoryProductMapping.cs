using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class InventoryProductMapping
{
    public static void ApplyInventoryProductMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<InventoryProduct>();

        e.ToTable("inventory_products");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id)
            .HasColumnName("id");

        e.Property(x => x.ProductCode)
            .HasColumnName("product_code")
            .IsRequired();

        e.Property(x => x.ProductName)
            .HasColumnName("product_name")
            .IsRequired();

        e.Property(x => x.UnitOfMeasure)
            .HasColumnName("unit_of_measure");

        e.Property(x => x.CreatedBy)
            .HasColumnName("created_by");

        e.Property(x => x.CreatedAt)
            .HasColumnName("created_at");

        e.Property(x => x.CategoryId)
            .HasColumnName("category_id");

        e.Property(x => x.Description)
            .HasColumnName("description");

        e.Property(x => x.CurrentStock)
            .HasColumnName("current_stock");

        e.Property(x => x.MinimumStock)
            .HasColumnName("minimum_stock");

        e.Property(x => x.IsActive)
            .HasColumnName("is_active");

        e.Property(x => x.UpdatedAt)
            .HasColumnName("updated_at");

        e.HasOne(x => x.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(x => x.CategoryId)
            .HasConstraintName("inventory_products_category_id_fkey");
    }
}