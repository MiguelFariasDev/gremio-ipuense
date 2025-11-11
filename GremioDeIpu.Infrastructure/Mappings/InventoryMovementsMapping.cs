using GremioDeIpu.Domain.Entities;
using GremioDeIpu.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class InventoryMovementMapping
{
    public static void ApplyInventoryMovementMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<InventoryMovement>();

        e.ToTable("inventory_movements");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.ProductId).HasColumnName("product_id");
        e.Property(x => x.MovementType)
            .HasColumnName("movement_type")
            .HasConversion<string>();
        e.Property(x => x.Quantity).HasColumnName("quantity");
        e.Property(x => x.PreviousStock).HasColumnName("previous_stock");
        e.Property(x => x.NewStock).HasColumnName("new_stock");
        e.Property(x => x.MovementDate).HasColumnName("movement_date");
        e.Property(x => x.CreatedBy).HasColumnName("created_by");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
        e.Property(x => x.DeliveredBy).HasColumnName("delivered_by");
        e.Property(x => x.ReceivedBy).HasColumnName("received_by");
        e.Property(x => x.Notes).HasColumnName("notes");

        e.HasOne(x => x.Product)
            .WithMany(p => p.Movements)
            .HasForeignKey(x => x.ProductId)
            .HasConstraintName("inventory_movements_product_id_fkey");
    }
}