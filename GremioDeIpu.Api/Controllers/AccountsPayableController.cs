using System.Data.Common;
using GremioDeIpu.Application.DTO.Request.Account;
using GremioDeIpu.Application.Extensions;
using GremioDeIpu.Application.Records.Request;
using GremioDeIpu.Application.Records.Response;
using GremioDeIpu.Application.Services;
using GremioDeIpu.Application.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GremioDeIpu.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize] 
public class AccountsPayableController(IAccountsPayableService service) : ControllerBase
{
    [HttpGet("pending")]
    public async Task<IActionResult> GetPending([FromQuery] int page = 1, [FromQuery] int pageSize = 25)
    {
        try
        {
            var result = await service.GetPendingAsync(page, pageSize);

            return Ok(result);
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    
    [HttpGet("paid")]
    public async Task<IActionResult> GetPaid([FromQuery] int page = 1, [FromQuery] int pageSize = 25)
    {
        var result = await service.GetPaidAsync(page, pageSize);
        
        return Ok(new ResultViewModel<PaginatedResult<AccountPayableResponse>>(result));
    }
    
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountPayableRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState.GetErrors());
        }
        
        try
        {
            var result = await service.CreateAsync(request);

            return CreatedAtAction(nameof(GetPending), new { id = result.Id }, result);
        }
        
        catch (Exception e)
        {
            return e switch
            {
                ArgumentException argEx => BadRequest(argEx.Message),
                DbException dbEx => BadRequest(dbEx.Message),
                _ => StatusCode(500, "Erro interno no servidor!")
            };
        }
    }

    [HttpPost("{id:guid}/pay")]
    public async Task<IActionResult> Pay([FromRoute] Guid id, [FromBody] PayAccountRequest request)
    {
        await service.PayAsync(id, request);
        
        return NoContent();
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        await service.DeleteAsync(id);
        
        return NoContent();
    }
}