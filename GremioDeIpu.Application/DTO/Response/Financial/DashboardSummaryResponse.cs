namespace GremioDeIpu.Application.DTO.Response.Financial;

public record DashboardSummaryResponse(
    decimal TotalExpensesMonth,
    decimal TotalRevenuesMonth,
    decimal BalanceMonth,
    int PendingAccountsCount,
    int ParkingOpenCount
);