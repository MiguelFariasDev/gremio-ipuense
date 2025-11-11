using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infraestructure.Mappings;

public static class RentPaymentMapping
{
    public static void ApplyRentPaymentMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<RentPayment>();

        e.ToTable("rent_payments");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id)
            .HasColumnName("id")
            .HasDefaultValueSql("gen_random_uuid()");

        e.Property(x => x.RentPointId)
            .HasColumnName("rent_point_id")
            .IsRequired();

        e.Property(x => x.PaymentAmount)
            .HasColumnName("payment_amount")
            .HasColumnType("numeric")
            .IsRequired();

        e.Property(x => x.PaymentDate)
            .HasColumnName("payment_date")
            .HasDefaultValueSql("now()");

        e.Property(x => x.Description)
            .HasColumnName("description")
            .IsRequired(false);

        e.Property(x => x.PaymentMethod)
            .HasConversion<string>()
            .HasColumnName("payment_method")
            .IsRequired();

        e.Property(x => x.CreatedAt)
            .HasColumnName("created_at")
            .HasDefaultValueSql("now()");

        e.Property(x => x.CreatedBy)
            .HasColumnName("created_by")
            .IsRequired()
            .HasMaxLength(255); 


        e.HasOne(x => x.RentPoint)
            .WithMany() 
            .HasForeignKey(x => x.RentPointId)
            .HasConstraintName("rent_payments_rent_point_id_fkey")
            .OnDelete(DeleteBehavior.Restrict);
    }
}