using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class RentPointMapping
{
    public static void ApplyRentPointMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<RentPoint>();

        e.ToTable("rent_points");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.PointName).HasColumnName("point_name").IsRequired();
        e.Property(x => x.MonthlyRentAmount).HasColumnName("monthly_rent_amount");
        e.Property(x => x.CurrentMonth).HasColumnName("current_month");
        e.Property(x => x.CurrentYear).HasColumnName("current_year");
        e.Property(x => x.IsActive).HasColumnName("is_active");
        e.Property(x => x.CreatedBy).HasColumnName("created_by");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
    }
}