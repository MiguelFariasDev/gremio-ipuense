using GremioDeIpu.Application.DTO.Request.Expense;
using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Application.Records.Request;
using GremioDeIpu.Domain.Entities;
using GremioDeIpu.Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Application.Services;

public class ExpenseService(AppDbContext context) : IExpenseService
{
    public async Task<ExpenseResponse> CreateAsync(CreateExpenseRequest request)
    {
        if (request.Amount <= 0)
            throw new ArgumentException("O valor deve ser maior que zero.");
        
        var now = DateTime.Now;

        var entity = new Expense
        {
            Id = Guid.NewGuid(),
            ReceiverName = request.ReceiverName.Trim(),
            Description = request.Description.Trim(),
            Amount = request.Amount,
            PaymentMethod = request.PaymentMethod,
            CreatedBy = request.CreatedBy,
            CreatedAt = now,
            UpdatedAt = now
        };

        context.Expenses.Add(entity);
        await context.SaveChangesAsync();

        return Map(entity);
    }

    public async Task<PaginatedResult<ExpenseResponse>> GetHistoryAsync(ExpenseSearchRequest filter, int page, int pageSize)
    {
        var query = context.Expenses
            .AsNoTracking()
            .AsQueryable();
        
        if (filter.From.HasValue)
            query = query.Where(e => e.CreatedAt >= filter.From.Value);

        if (filter.To.HasValue)
            query = query.Where(e => e.CreatedAt <= filter.To.Value);
        
        if (filter.PaymentMethod.HasValue)
            query = query.Where(e => e.PaymentMethod == filter.PaymentMethod);
        
        if (!string.IsNullOrWhiteSpace(filter.ReceiverName))
        {
            var term = filter.ReceiverName.Trim().ToLower();
            query = query.Where(e =>
                e.ReceiverName.Contains(term, StringComparison.CurrentCultureIgnoreCase) ||
                e.Description.Contains(term, StringComparison.CurrentCultureIgnoreCase));
        }
        
        query = query.OrderByDescending(e => e.CreatedAt);

        var total = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var mapped = items
            .Select(e => new ExpenseResponse(
                e.Id,
                e.ReceiverName,
                e.Description,
                e.Amount,
                e.PaymentMethod,
                e.CreatedBy,
                e.CreatedAt
            ))
            .ToList();

        return new PaginatedResult<ExpenseResponse>
        {
            Items =  mapped,
            Page =  page,
            PageSize = pageSize,
            TotalItems = query.Count(),
            TotalPages = (int)Math.Ceiling((double)total / pageSize)
        };
    }

    public async Task<IReadOnlyList<ExpenseResponse>> GetAllAsync()
    {
        var items = await context.Expenses
            .AsNoTracking()
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();

        return items.Select(Map).ToList();
    }

    public async Task DeleteAsync(Guid id)
    {
        var entity = await context.Expenses.FirstOrDefaultAsync(x => x.Id == id);

        if (entity is null)
            throw new KeyNotFoundException("Despesa não encontrada.");

        context.Expenses.Remove(entity);
        await context.SaveChangesAsync();
    }
    
    private static ExpenseResponse Map(Expense x) =>
        new(
            x.Id,
            x.ReceiverName,
            x.Description,
            x.Amount,
            x.PaymentMethod,
            x.CreatedBy,
            x.CreatedAt
        );
}