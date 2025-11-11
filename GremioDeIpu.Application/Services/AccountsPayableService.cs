using GremioDeIpu.Application.DTO.Request.Account;
using GremioDeIpu.Application.Records.Request;
using GremioDeIpu.Application.Records.Response;
using GremioDeIpu.Domain.Entities;
using GremioDeIpu.Domain.Enums;
using GremioDeIpu.Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Application.Services;

public class AccountsPayableService(AppDbContext context) : IAccountsPayableService
{
    public async Task<AccountPayableResponse> CreateAsync(CreateAccountPayableRequest request)
    {
        if (request.Amount <= 0)
            throw new ArgumentException("O valor da conta deve ser positivo.");

        var entity = new AccountsPayable()
        {
            Id = Guid.NewGuid(),
            ReceiverName = request.ReceiverName.Trim(),
            Description = request.Description.Trim(),
            Amount = request.Amount,
            DueDate = request.DueDate.Date,
            Status = Status.PENDING,
            CreatedAt = DateTime.Now,
            CreatedBy = request.CreatedBy
        };

        context.AccountsPayables.Add(entity);
        await context.SaveChangesAsync();

        return MapToResponse(entity);
    }

    public async Task<PaginatedResult<AccountPayableResponse>> GetPendingAsync(int page, int pageSize)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;

        var query = context.AccountsPayables
            .AsNoTracking()
            .Where(x => x.Status == Status.PENDING)
            .OrderBy(x => x.DueDate);

        var totalItems = await query.CountAsync();
        
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResult<AccountPayableResponse>
        {
            Items = items.Select(MapToResponse).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = (int) Math.Ceiling(totalItems / (double)pageSize)
        };
    }

    public async Task<PaginatedResult<AccountPayableResponse>> GetPaidAsync(int page, int pageSize)
    {
        if (page <= 0) page = 1;
        
        if (pageSize <= 0) pageSize = 10;

        var query = context.AccountsPayables
            .AsNoTracking()
            .Where(x => x.Status == Status.PAID)
            .OrderByDescending(x => x.PaidAt);

        var totalItems = await query.CountAsync();
        
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PaginatedResult<AccountPayableResponse>
        {
            Items = items.Select(MapToResponse).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize)
        };
    }

    public async Task PayAsync(Guid id, PayAccountRequest request)
    {
        var account = await context.AccountsPayables
            .FirstOrDefaultAsync(x => x.Id == id);

        if (account == null)
            throw new KeyNotFoundException("Conta a pagar não encontrada.");

        if (account.Status != Status.PENDING)
            throw new InvalidOperationException("Somente contas pendentes podem ser pagas.");

        if (!Enum.IsDefined(typeof(PaymentMethod), request.PaymentMethod))
            throw new ArgumentException("Forma de pagamento inválida.");
        
        account.Status = Status.PAID;
        account.PaidAt = DateTime.Now;
        account.PaymentMethod = request.PaymentMethod;
        
        var expense = new Expense
        {
            Id = Guid.NewGuid(),
            ReceiverName = account.ReceiverName,
            Description = account.Description,
            Amount = account.Amount,
            PaymentMethod = request.PaymentMethod,
            CreatedBy = request.PaidBy,
            CreatedAt = DateTime.Now
        };

        context.Expenses.Add(expense);

        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var account = await context.AccountsPayables
            .FirstOrDefaultAsync(x => x.Id == id);

        if (account == null)
            throw new KeyNotFoundException("Conta a pagar não encontrada.");

        if (account.Status != Status.PENDING)
            throw new InvalidOperationException("Apenas contas pendentes podem ser excluídas.");

        context.AccountsPayables.Remove(account);
        await context.SaveChangesAsync();
    }

    private static AccountPayableResponse MapToResponse(AccountsPayable x)
    {
        return new AccountPayableResponse
        {
            Id = x.Id,
            ReceiverName = x.ReceiverName,
            Description = x.Description,
            Amount = x.Amount,
            DueDate = x.DueDate,
            Status = x.Status,
            CreatedAt = x.CreatedAt,
            CreatedBy = x.CreatedBy,
            PaidAt = x.PaidAt,
            PaymentMethod = x.PaymentMethod
        };
    }
}