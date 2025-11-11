using System.Data.Common;
using System.Net;
using GremioDeIpu.Application.DTO.Request;
using GremioDeIpu.Application.Extensions;
using GremioDeIpu.Application.Interfaces;
using GremioDeIpu.Application.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GremioDeIpu.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountController(IUserService service) : ControllerBase
{
    [HttpPost]
    [Route("change-password")]
    public async Task<IActionResult> ResetPassword([FromBody] ChangePasswordRequest request)
    {
        if(!ModelState.IsValid)
            return BadRequest(new ResultViewModel<List<string>>(ModelState.GetErrors()));
        
        try
        {
            await service.ChangePasswordAsync(request);

            return Ok(new ResultViewModel<dynamic>(new
            {
                Id = request.UserId,
                Message = "Senha alterada com sucesso",
                request.NewPassword
            }));
        }
        catch (DbException)
        {
            return StatusCode(500, new ResultViewModel<string>("Erro ao salvar no banco de dados"));
        }
        catch (Exception)
        {
            return StatusCode((int) HttpStatusCode.ServiceUnavailable, new ResultViewModel<string>("Banco de dados não está funcionando"));
        }
    }
}