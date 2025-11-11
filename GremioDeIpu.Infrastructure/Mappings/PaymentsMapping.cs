using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class PaymentMapping
{
    public static void ApplyPaymentMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Payment>();

        e.ToTable("payments");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.BancaId).HasColumnName("banca_id");
        e.Property(x => x.UserId).HasColumnName("user_id");
        e.Property(x => x.Amount).HasColumnName("amount");
        e.Property(x => x.IsCancelled).HasColumnName("is_cancelled");
        e.Property(x => x.IsRecadastramento).HasColumnName("is_recadastramento");
        e.Property(x => x.PaymentDate).HasColumnName("payment_date");
        e.Property(x => x.WeekNumber).HasColumnName("week_number");
        e.Property(x => x.WeekYear).HasColumnName("week_year");
        e.Property(x => x.PaymentMethod).HasColumnName("payment_method");
        e.Property(x => x.RecadastramentoPeriod).HasColumnName("recadastramento_period");
        e.Property(x => x.PaymentGroupId).HasColumnName("payment_group_id");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
        e.Property(x => x.CancelledAt).HasColumnName("cancelled_at");
        e.Property(x => x.CancelledBy).HasColumnName("cancelled_by");

        e.HasOne(x => x.Banca)
            .WithMany(b => b.Payments)
            .HasForeignKey(x => x.BancaId)
            .HasConstraintName("payments_banca_id_fkey");

        e.HasOne(x => x.User)
            .WithMany(u => u.Payments)
            .HasForeignKey(x => x.UserId)
            .HasConstraintName("payments_user_id_fkey");

        e.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CancelledBy)
            .HasConstraintName("payments_cancelled_by_fkey");
    }
}