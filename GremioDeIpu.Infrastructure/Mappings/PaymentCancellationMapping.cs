using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class PaymentCancellationMapping
{
    public static void ApplyPaymentCancellationMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<PaymentCancellation>();

        e.ToTable("payment_cancellations");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.PaymentId).HasColumnName("payment_id");
        e.Property(x => x.BancaName).HasColumnName("banca_name");
        e.Property(x => x.UserName).HasColumnName("user_name");
        e.Property(x => x.PaymentMethod).HasColumnName("payment_method");
        e.Property(x => x.OriginalAmount).HasColumnName("original_amount");
        e.Property(x => x.Reason).HasColumnName("reason");
        e.Property(x => x.WeekInfo).HasColumnName("week_info");
        e.Property(x => x.CancelledBy).HasColumnName("cancelled_by");
        e.Property(x => x.CancelledAt).HasColumnName("cancelled_at");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");

        // Se quiser FK lógica:
        // e.HasOne<Payment>().WithMany().HasForeignKey(x => x.PaymentId);
    }
}