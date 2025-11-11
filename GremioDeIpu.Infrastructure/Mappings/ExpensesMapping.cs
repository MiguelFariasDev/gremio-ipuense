using GremioDeIpu.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.Mappings;

public static class ExpenseMapping
{
    public static void ApplyExpenseMapping(this ModelBuilder modelBuilder)
    {
        var e = modelBuilder.Entity<Expense>();

        e.ToTable("expenses");

        e.HasKey(x => x.Id);

        e.Property(x => x.Id).HasColumnName("id");
        e.Property(x => x.Amount).HasColumnName("amount");
        e.Property(x => x.PaymentMethod).HasColumnName("payment_method");
        e.Property(x => x.ReceiverName).HasColumnName("receiver_name");
        e.Property(x => x.Description).HasColumnName("description");
        e.Property(x => x.CreatedBy).HasColumnName("created_by");
        e.Property(x => x.CreatedAt).HasColumnName("created_at");
        e.Property(x => x.UpdatedAt).HasColumnName("updated_at");
    }
}