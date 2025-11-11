using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public static class BoxPaymentMapping
{
    public static void ApplyBoxPaymentMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<BoxPayment>();

        e.ToTable("box_payments");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.BoxId).HasColumnName("box_id");
        e.Property(x => x.PaymentAmount).HasColumnName("payment_amount");
        e.Property(x => x.PaymentDate).HasColumnName("payment_date");
        e.Property(x => x.PaymentMethod).HasColumnName("payment_method");
        e.Property(x => x.CreatedBy).HasColumnName("created_by");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
        e.Property(x => x.Description).HasColumnName("description");

        e.HasOne(x => x.Box)
            .WithMany(b => b.BoxPayments)
            .HasForeignKey(x => x.BoxId)
            .HasConstraintName("box_payments_box_id_fkey");
    }
}