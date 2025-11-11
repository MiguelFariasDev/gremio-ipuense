using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class MiscRevenueMapping
{
    public static void ApplyMiscRevenueMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<MiscRevenue>();

        e.ToTable("misc_revenues");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Amount).HasColumnName("amount");
        e.Property(x => x.PaymentMethod).HasColumnName("payment_method");
        e.Property(x => x.Description).HasColumnName("description");
        e.Property(x => x.RevenueDate).HasColumnName("revenue_date");
        e.Property(x => x.CreatedBy).HasColumnName("created_by");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
    }
}