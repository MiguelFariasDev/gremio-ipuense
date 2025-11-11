using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class AccountsPayableMapping
{
    public static void ApplyAccountsPayableMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<AccountsPayable>();

        e.ToTable("accounts_payable");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Amount).HasColumnName("amount");
        e.Property(x => x.DueDate).HasColumnName("due_date");
        e.Property(x => x.ReceiverName).HasColumnName("receiver_name");
        e.Property(x => x.Description).HasColumnName("description");
        e.Property(x => x.Status).HasColumnName("status");
        e.Property(x => x.CreatedBy).HasColumnName("created_by");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
        e.Property(x => x.PaidAt).HasColumnName("paid_at");
        e.Property(x => x.PaymentMethod).HasColumnName("payment_method");

        e.HasOne<User>()
            .WithMany()
            .HasForeignKey(x => x.CreatedBy)
            .HasConstraintName("accounts_payable_created_by_fkey");
    }
}