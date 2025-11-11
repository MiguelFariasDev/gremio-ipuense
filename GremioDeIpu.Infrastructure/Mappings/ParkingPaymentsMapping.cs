using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class ParkingPaymentMapping
{
    public static void ApplyParkingPaymentMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<ParkingPayment>();

        e.ToTable("parking_payments");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Amount).HasColumnName("amount");
        e.Property(x => x.Plate).HasColumnName("plate").IsRequired();
        e.Property(x => x.VehicleType)
            .HasColumnName("vehicle_type")
            .HasConversion<string>();
        e.Property(x => x.PaymentMethod).HasColumnName("payment_method");
        e.Property(x => x.PaymentDate).HasColumnName("payment_date");
        e.Property(x => x.CreatedBy).HasColumnName("created_by");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
    }
}