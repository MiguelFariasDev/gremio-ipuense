using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Application.Records.Request;
using GremioDeIpu.Application.Records.Response;
using GremioDeIpu.Domain.Entities;
using GremioDeIpu.Infrastructure.DataBase;
using Microsoft.EntityFrameworkCore;

namespace GremioDeIpu.Application.Services;

public class AssemblerService(AppDbContext context) : IAssemblerService
{
    public async Task<List<AssemblerResponse>> GetAllAsync()
    { 
        var assemblers = await context.Assemblers
            .AsNoTracking()
            .OrderBy(a => a.Name)
            .ToListAsync();

        return assemblers.Select(MapToResponse).ToList();
    }

    public async Task<AssemblerResponse> CreateAsync(AssemblerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Nome do montador é obrigatório.");

        var normalizedName = request.Name.Trim().ToLower();

        var exists = await context.Assemblers
            .AnyAsync(a => a.Name.Equals(normalizedName, StringComparison.CurrentCultureIgnoreCase));

        if (exists)
            throw new InvalidOperationException("Já existe um montador com este nome.");
        
        var assembler = new Assembler
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Cpf = string.IsNullOrWhiteSpace(request.Cpf) ? null : request.Cpf.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            CreatedAt = DateTime.Now
        };

        context.Assemblers.Add(assembler);
        await context.SaveChangesAsync();

        return MapToResponse(assembler);
    }

    public async Task RemoveAsync(Guid id)
    {
        var assembler = await context.Assemblers
            .FirstOrDefaultAsync(a => a.Id == id);

        if (assembler == null)
            throw new KeyNotFoundException("Montador não encontrado.");

        context.Assemblers.Remove(assembler);
        
        await context.SaveChangesAsync();
    }
    
    private static AssemblerResponse MapToResponse(Assembler a)
        => new()
        {
            Id = a.Id,
            Name = a.Name,
            Cpf = a.Cpf,
            Phone = a.Phone,
            Email = a.Email,
            CreatedAt = a.CreatedAt
        };
}