namespace GremioDeIpu.Application.DTO.Response.Financial;

public record WeeklyFinancialReportResponse(
    DateTime WeekStart,
    DateTime WeekEnd,
    decimal TotalExpenses,
    decimal TotalRevenues,
    decimal Balance,
    IReadOnlyList<ExpenseResponse> Expenses,
    IReadOnlyList<MiscRevenueResponse> Revenues
);