using GremioDeIpu.Application.DTO.Request.Expense;
using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Records.Request;

namespace GremioDeIpu.Application.Interfaces;

public interface IExpenseService
{
    Task<ExpenseResponse> CreateAsync(CreateExpenseRequest request);
    Task<IReadOnlyList<ExpenseResponse>> GetAllAsync();
    Task DeleteAsync(Guid id);
}