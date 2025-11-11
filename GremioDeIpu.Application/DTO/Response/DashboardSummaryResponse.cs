namespace GremioDeIpu.Application.DTO.Response;

public record ModuleKpi(
    string Module,   // "Parking", "AccountsPayable", "Expenses", "Revenues"
    decimal Amount,  // valor agregado
    int Count        // registros relacionados
);

public record DashboardSummaryResponse(
    DateTime From,
    DateTime To,
    decimal TotalRevenues,
    decimal TotalExpenses,
    decimal Balance,
    int PendingAccountsCount,
    int ParkingOpenCount,
    int PendingWeeksCount,
    decimal TotalDebt,
    IReadOnlyList<ModuleKpi> Modules
);