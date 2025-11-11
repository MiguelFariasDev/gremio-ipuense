using GremioDeIpu.Application.DTO.Response;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Application.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GremioDeIpu.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExpensesController(IExpenseService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ResultViewModel<IReadOnlyList<ExpenseResponse>>>> GetAllAsync()
    {
        try
        {
            var expenses = await service.GetAllAsync();
            
            return Ok(new ResultViewModel<IReadOnlyList<ExpenseResponse>>(expenses));
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
    
    /*public Task<ExpenseResponse> CreateAsync(CreateExpenseRequest request)
    {
        
    }
    
    Task DeleteAsync(Guid id);*/
    
}