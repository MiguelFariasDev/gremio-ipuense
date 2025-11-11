using GremioDeIpu.Domain.Entities;
using GremioDeIpu.Infraestructure.Mappings;
using GremioDeIpu.Infrastructure.Mappings;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Infrastructure.DataBase;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<Assembler> Assemblers => Set<Assembler>();
    public DbSet<Banca> Bancas => Set<Banca>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<PaymentCancellation> PaymentCancellations => Set<PaymentCancellation>();
    public DbSet<AccountsPayable> AccountsPayables => Set<AccountsPayable>();
    public DbSet<Box> Boxes => Set<Box>();
    public DbSet<BoxPayment> BoxPayments => Set<BoxPayment>();
    public DbSet<RentPoint> RentPoints => Set<RentPoint>();
    public DbSet<RentPayment> RentPayments => Set<RentPayment>();
    public DbSet<InventoryCategory> InventoryCategories => Set<InventoryCategory>();
    public DbSet<InventoryProduct> InventoryProducts => Set<InventoryProduct>();
    public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();
    public DbSet<MiscRevenue> MiscRevenues => Set<MiscRevenue>();
    public DbSet<ParkingPayment> ParkingPayments => Set<ParkingPayment>();
    public DbSet<Expense> Expenses => Set<Expense>();
    public DbSet<TransferReceipt> TransferReceipts => Set<TransferReceipt>();
    public DbSet<SystemSetting> SystemSettings => Set<SystemSetting>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyUserMapping();
        modelBuilder.ApplyUserSessionMapping();
        modelBuilder.ApplyAssemblerMapping();
        modelBuilder.ApplyBancaMapping();
        modelBuilder.ApplyPaymentMapping();
        modelBuilder.ApplyPaymentCancellationMapping();
        modelBuilder.ApplyAccountsPayableMapping();
        modelBuilder.ApplyBoxMapping();
        modelBuilder.ApplyBoxPaymentMapping();
        modelBuilder.ApplyRentPointMapping();
        modelBuilder.ApplyRentPaymentMapping();
        modelBuilder.ApplyInventoryCategoryMapping();
        modelBuilder.ApplyInventoryProductMapping();
        modelBuilder.ApplyInventoryMovementMapping();
        modelBuilder.ApplyMiscRevenueMapping();
        modelBuilder.ApplyParkingPaymentMapping();
        modelBuilder.ApplyExpenseMapping();
        modelBuilder.ApplyTransferReceiptMapping();
        modelBuilder.ApplySystemSettingMapping();
    }
}
